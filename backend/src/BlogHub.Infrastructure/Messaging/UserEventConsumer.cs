using System.Text;
using System.Text.Json;
using BlogHub.Application.Users.Commands.CreateUser;
using BlogHub.Application.Users.Commands.DeleteUser;
using BlogHub.Domain.Events;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BlogHub.Infrastructure.Messaging;

internal sealed class UserEventConsumer : BackgroundService
{
    private const string QueueName = "bloghub.user-events";
    private const string CreatedRoutingKey = "user.created";
    private const string DeletedRoutingKey = "user.deleted";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<UserEventConsumer> _logger;

    public UserEventConsumer(
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<UserEventConsumer> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "User event consumer stopped. Retrying in 5 seconds.");

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.Host,
            Port = _options.Port,
            UserName = _options.User,
            Password = _options.Password,
            VirtualHost = _options.VirtualHost
        };

        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(
            cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: _options.Exchange,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: _options.Exchange,
            routingKey: CreatedRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: _options.Exchange,
            routingKey: DeletedRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 10,
            global: false,
            cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, args) => HandleAsync(channel, args, cancellationToken);

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);

        _logger.LogInformation("User event consumer is listening on queue {Queue}", QueueName);

        await Task.Delay(Timeout.Infinite, cancellationToken);
    }

    private async Task HandleAsync(
        IChannel channel,
        BasicDeliverEventArgs args,
        CancellationToken cancellationToken)
    {
        try
        {
            var body = Encoding.UTF8.GetString(args.Body.ToArray());

            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            switch (args.RoutingKey)
            {
                case CreatedRoutingKey:
                {
                    var userEvent = JsonSerializer.Deserialize<UserCreatedEvent>(body);
                    if (userEvent is not null)
                    {
                        await mediator.Send(
                            new CreateUserCommand(userEvent.Id, userEvent.Name),
                            cancellationToken);
                    }

                    break;
                }
                case DeletedRoutingKey:
                {
                    var userEvent = JsonSerializer.Deserialize<UserDeletedEvent>(body);
                    if (userEvent is not null)
                    {
                        await mediator.Send(
                            new DeleteUserCommand(userEvent.Id),
                            cancellationToken);
                    }

                    break;
                }
                default:
                    _logger.LogWarning("Unknown user event routing key {RoutingKey}", args.RoutingKey);
                    break;
            }

            await channel.BasicAckAsync(args.DeliveryTag, multiple: false, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to handle user event with routing key {RoutingKey}",
                args.RoutingKey);

            await channel.BasicNackAsync(
                args.DeliveryTag,
                multiple: false,
                requeue: false,
                cancellationToken);
        }
    }
}
