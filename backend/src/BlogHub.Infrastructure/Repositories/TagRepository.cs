using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using BlogHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Infrastructure.Repositories;

internal sealed class TagRepository(BlogHubDbContext dbContext) : ITagRepository
{
    public Task<Tag?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Tags.FirstOrDefaultAsync(tag => tag.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Tag>> ListAsync(
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Tags.AsNoTracking();

        if (userId.HasValue)
            query = query.Where(tag => tag.UserId == userId.Value);

        return await query
            .OrderBy(tag => tag.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Tag>> ListByArticleIdAsync(
        Guid articleId,
        CancellationToken cancellationToken)
    {
        return await (
                from link in dbContext.ArticleTags.AsNoTracking()
                join tag in dbContext.Tags.AsNoTracking() on link.TagId equals tag.Id
                where link.ArticleId == articleId
                orderby tag.Name
                select tag)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, IReadOnlyList<Tag>>> ListByArticleIdsAsync(
        IReadOnlyCollection<Guid> articleIds,
        CancellationToken cancellationToken)
    {
        if (articleIds.Count == 0)
            return new Dictionary<Guid, IReadOnlyList<Tag>>();

        var rows = await (
                from link in dbContext.ArticleTags.AsNoTracking()
                join tag in dbContext.Tags.AsNoTracking() on link.TagId equals tag.Id
                where articleIds.Contains(link.ArticleId)
                orderby tag.Name
                select new { link.ArticleId, Tag = tag })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(row => row.ArticleId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<Tag>)group.Select(row => row.Tag).ToArray());
    }

    public Task<bool> ExistsAsync(
        Guid userId,
        string name,
        CancellationToken cancellationToken)
    {
        var normalized = name.ToLowerInvariant();

        return dbContext.Tags.AnyAsync(
            tag => tag.UserId == userId && tag.Name.ToLower() == normalized,
            cancellationToken);
    }

    public async Task AddAsync(Tag tag, CancellationToken cancellationToken)
    {
        await dbContext.Tags.AddAsync(tag, cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            throw new ConflictException($"Tag '{tag.Name}' already exists.", exception);
        }
    }

    public async Task DeleteAsync(Tag tag, CancellationToken cancellationToken)
    {
        dbContext.Tags.Remove(tag);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
