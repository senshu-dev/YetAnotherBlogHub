namespace BlogHub.Domain.Events;

public sealed record UserCreatedEvent(Guid Id, string Name);
