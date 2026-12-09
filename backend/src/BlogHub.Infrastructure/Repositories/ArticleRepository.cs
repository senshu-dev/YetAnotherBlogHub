using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Models;
using BlogHub.Domain.Entities;
using BlogHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Infrastructure.Repositories;

internal sealed class ArticleRepository(BlogHubDbContext dbContext) : IArticleRepository
{
    public Task<Article?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Articles.FirstOrDefaultAsync(article => article.Id == id, cancellationToken);

    public async Task<PagedResult<Article>> ListAsync(
        int page,
        int size,
        string? search,
        string? sortBy,
        string? sortDirection,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Articles.AsNoTracking();

        if (userId.HasValue)
            query = query.Where(article => article.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();

            query = query.Where(article =>
                article.Title.ToLower().Contains(term) ||
                (article.Details != null && article.Details.ToLower().Contains(term)));
        }

        var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy?.ToLowerInvariant() switch
        {
            "title" => descending
                ? query.OrderByDescending(article => article.Title)
                : query.OrderBy(article => article.Title),
            "updatedat" => descending
                ? query.OrderByDescending(article => article.UpdatedAt)
                : query.OrderBy(article => article.UpdatedAt),
            _ => descending
                ? query.OrderByDescending(article => article.CreatedAt)
                : query.OrderBy(article => article.CreatedAt)
        };

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(page * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<Article>(items, page, size, total);
    }

    public async Task AddAsync(Article article, CancellationToken cancellationToken)
    {
        await dbContext.Articles.AddAsync(article, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Article article, CancellationToken cancellationToken)
    {
        dbContext.Articles.Update(article);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Article article, CancellationToken cancellationToken)
    {
        dbContext.Articles.Remove(article);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
