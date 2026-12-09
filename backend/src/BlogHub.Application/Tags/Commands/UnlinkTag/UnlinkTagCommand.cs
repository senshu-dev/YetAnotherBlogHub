using MediatR;

namespace BlogHub.Application.Tags.Commands.UnlinkTag;

public sealed record UnlinkTagCommand(Guid UserId, Guid ArticleId, Guid TagId) : IRequest<Guid>;
