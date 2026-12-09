using MediatR;

namespace BlogHub.Application.Comments.Commands.DeleteComment;

public sealed record DeleteCommentCommand(
    Guid Id,
    Guid ArticleId,
    Guid UserId) : IRequest<Guid>;
