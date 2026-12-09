using BlogHub.Application.Comments.Models;
using MediatR;

namespace BlogHub.Application.Comments.Queries.GetArticleComments;

public sealed record GetArticleCommentsQuery(Guid ArticleId)
    : IRequest<IReadOnlyList<CommentDto>>;
