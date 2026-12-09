using System.Text.Json;
using BlogHub.Domain.Events;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace BlogHub.Identity.Services;

internal sealed class RabbitMqUserEventPublisher : IUserEventPublisher, IAsyncDisposable
{
    private const string CreatedRoutingKey = "user.created";
    private const string DeletedRoutingKey = "user.deleted";
    private const string QueueName = "bloghub.user-events";

    private readonly RabbitMqOptions _options;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqUserEventPublisher(IOptions<RabbitMqOptions> options) =>
        _options = options.Value;

    public Task PublishAsync(
        UserCreatedEvent userCreatedEvent,
        CancellationToken cancellationToken = default) =>
        PublishAsync(CreatedRoutingKey, userCreatedEvent, cancellationToken);

    public Task PublishAsync(
        UserDeletedEvent userDeletedEvent,
        CancellationToken cancellationToken = default) =>
        PublishAsync(DeletedRoutingKey, userDeletedEvent, cancellationToken);

    private async Task PublishAsync<TEvent>(
        string routingKey,
        TEvent userEvent,
        CancellationToken cancellationToken)
    {
        var channel = await GetChannelAsync(cancellationToken);
        var body = JsonSerializer.SerializeToUtf8Bytes(userEvent);

        await channel.BasicPublishAsync(
            exchange: _options.Exchange,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json"
            },
            body: body,
            cancellationToken: cancellationToken);
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null)
            return _channel;

        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (_channel is not null)
                return _channel;

            var factory = new ConnectionFactory
            {
                HostName = _options.Host,
                Port = _options.Port,
                UserName = _options.User,
                Password = _options.Password,
                VirtualHost = _options.VirtualHost
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _channel.ExchangeDeclareAsync(
                exchange: _options.Exchange,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await _channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken);

            await _channel.QueueBindAsync(
                queue: QueueName,
                exchange: _options.Exchange,
                routingKey: CreatedRoutingKey,
                arguments: null,
                cancellationToken: cancellationToken);

            await _channel.QueueBindAsync(
                queue: QueueName,
                exchange: _options.Exchange,
                routingKey: DeletedRoutingKey,
                arguments: null,
                cancellationToken: cancellationToken);

            return _channel;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
            await _channel.CloseAsync();

        if (_connection is not null)
            await _connection.CloseAsync();

        _gate.Dispose();
    }
}
