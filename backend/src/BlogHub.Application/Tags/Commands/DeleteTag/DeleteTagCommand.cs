using MediatR;

namespace BlogHub.Application.Tags.Commands.DeleteTag;

public sealed record DeleteTagCommand(Guid Id, Guid UserId) : IRequest<Guid>;
