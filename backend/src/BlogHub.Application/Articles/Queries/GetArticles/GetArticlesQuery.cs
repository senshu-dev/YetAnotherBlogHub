using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Models;
using MediatR;

namespace BlogHub.Application.Articles.Queries.GetArticles;

public sealed record GetArticlesQuery(
    int Page,
    int Size,
    string? Search,
    string? SortBy,
    string? SortDirection) : IRequest<PagedResult<ArticleListItem>>;
