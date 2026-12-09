using BlogHub.Domain.Entities;

namespace BlogHub.Application.Common.Interfaces;

public interface ITagRepository
{
    Task<Tag?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Tag>> ListAsync(Guid? userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Tag>> ListByArticleIdAsync(Guid articleId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, IReadOnlyList<Tag>>> ListByArticleIdsAsync(
        IReadOnlyCollection<Guid> articleIds,
        CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid userId, string name, CancellationToken cancellationToken);

    Task AddAsync(Tag tag, CancellationToken cancellationToken);

    Task DeleteAsync(Tag tag, CancellationToken cancellationToken);
}
