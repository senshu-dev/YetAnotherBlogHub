using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Models;
using MediatR;

namespace BlogHub.Application.Articles.Queries.GetArticles;

internal sealed class GetArticlesQueryHandler
    : IRequestHandler<GetArticlesQuery, PagedResult<ArticleListItem>>
{
    private readonly IArticleRepository _articleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITagRepository _tagRepository;

    public GetArticlesQueryHandler(
        IArticleRepository articleRepository,
        IUserRepository userRepository,
        ITagRepository tagRepository)
    {
        _articleRepository = articleRepository;
        _userRepository = userRepository;
        _tagRepository = tagRepository;
    }

    public async Task<PagedResult<ArticleListItem>> Handle(
        GetArticlesQuery request,
        CancellationToken cancellationToken)
    {
        var page = await _articleRepository.ListAsync(
            request.Page,
            request.Size,
            request.Search,
            request.SortBy,
            request.SortDirection,
            null,
            cancellationToken);

        if (page.Items.Count == 0)
            return new PagedResult<ArticleListItem>(Array.Empty<ArticleListItem>(), request.Page, request.Size, 0);

        var userIds = page.Items
            .Select(article => article.UserId)
            .Distinct()
            .ToArray();

        var articleIds = page.Items
            .Select(article => article.Id)
            .ToArray();

        var users = await _userRepository.GetByIdsAsync(userIds, cancellationToken);
        var tags = await _tagRepository.ListByArticleIdsAsync(articleIds, cancellationToken);

        return new PagedResult<ArticleListItem>(
            ArticleListMapper.Map(page.Items, users, tags),
            page.Page,
            page.Size,
            page.Total);
    }
}
