using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using BlogHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Infrastructure.Repositories;

internal sealed class CommentRepository(BlogHubDbContext dbContext) : ICommentRepository
{
    public Task<Comment?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Comments.FirstOrDefaultAsync(comment => comment.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Comment>> ListByArticleIdAsync(
        Guid articleId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Comments
            .AsNoTracking()
            .Where(comment => comment.ArticleId == articleId)
            .OrderBy(comment => comment.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Comment comment, CancellationToken cancellationToken)
    {
        await dbContext.Comments.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Comment comment, CancellationToken cancellationToken)
    {
        dbContext.Comments.Remove(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
