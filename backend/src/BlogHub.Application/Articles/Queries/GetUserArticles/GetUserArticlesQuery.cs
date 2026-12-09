using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Models;
using MediatR;

namespace BlogHub.Application.Articles.Queries.GetUserArticles;

public sealed record GetUserArticlesQuery(
    Guid UserId,
    int Page,
    int Size,
    string? Search,
    string? SortBy,
    string? SortDirection) : IRequest<PagedResult<ArticleListItem>>;
