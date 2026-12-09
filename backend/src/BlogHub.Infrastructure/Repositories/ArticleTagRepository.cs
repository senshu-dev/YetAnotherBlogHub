using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using BlogHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Infrastructure.Repositories;

internal sealed class ArticleTagRepository(BlogHubDbContext dbContext) : IArticleTagRepository
{
    public Task<ArticleTag?> GetAsync(
        Guid articleId,
        Guid tagId,
        CancellationToken cancellationToken) =>
        dbContext.ArticleTags.FirstOrDefaultAsync(
            link => link.ArticleId == articleId && link.TagId == tagId,
            cancellationToken);

    public async Task AddAsync(ArticleTag link, CancellationToken cancellationToken)
    {
        await dbContext.ArticleTags.AddAsync(link, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(ArticleTag link, CancellationToken cancellationToken)
    {
        dbContext.ArticleTags.Remove(link);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
