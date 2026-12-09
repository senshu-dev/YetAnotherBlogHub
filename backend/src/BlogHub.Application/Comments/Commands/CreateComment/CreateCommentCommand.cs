using MediatR;

namespace BlogHub.Application.Comments.Commands.CreateComment;

public sealed record CreateCommentCommand(
    Guid UserId,
    Guid ArticleId,
    string Content) : IRequest<Guid>;
