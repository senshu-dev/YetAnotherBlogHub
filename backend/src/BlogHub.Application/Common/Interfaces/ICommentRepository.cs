using BlogHub.Domain.Entities;

namespace BlogHub.Application.Common.Interfaces;

public interface ICommentRepository
{
    Task<Comment?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Comment>> ListByArticleIdAsync(Guid articleId, CancellationToken cancellationToken);

    Task AddAsync(Comment comment, CancellationToken cancellationToken);

    Task DeleteAsync(Comment comment, CancellationToken cancellationToken);
}
