using MediatR;

namespace BlogHub.Application.Tags.Commands.LinkTag;

public sealed record LinkTagCommand(Guid UserId, Guid ArticleId, Guid TagId) : IRequest<Guid>;
