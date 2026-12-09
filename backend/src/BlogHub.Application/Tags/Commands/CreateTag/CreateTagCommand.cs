using MediatR;

namespace BlogHub.Application.Tags.Commands.CreateTag;

public sealed record CreateTagCommand(Guid UserId, string Name) : IRequest<Guid>;
