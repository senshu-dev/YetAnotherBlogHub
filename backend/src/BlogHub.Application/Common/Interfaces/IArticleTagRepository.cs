using BlogHub.Domain.Entities;

namespace BlogHub.Application.Common.Interfaces;

public interface IArticleTagRepository
{
    Task<ArticleTag?> GetAsync(Guid articleId, Guid tagId, CancellationToken cancellationToken);

    Task AddAsync(ArticleTag link, CancellationToken cancellationToken);

    Task DeleteAsync(ArticleTag link, CancellationToken cancellationToken);
}
