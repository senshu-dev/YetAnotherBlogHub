using BlogHub.Domain.Events;

namespace BlogHub.Identity.Services;

public interface IUserEventPublisher
{
    Task PublishAsync(UserCreatedEvent userCreatedEvent, CancellationToken cancellationToken = default);

    Task PublishAsync(UserDeletedEvent userDeletedEvent, CancellationToken cancellationToken = default);
}
