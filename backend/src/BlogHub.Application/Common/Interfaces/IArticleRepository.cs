using BlogHub.Application.Common.Models;
using BlogHub.Domain.Entities;

namespace BlogHub.Application.Common.Interfaces;

public interface IArticleRepository
{
    Task<Article?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<Article>> ListAsync(
        int page,
        int size,
        string? search,
        string? sortBy,
        string? sortDirection,
        Guid? userId,
        CancellationToken cancellationToken);

    Task AddAsync(Article article, CancellationToken cancellationToken);

    Task UpdateAsync(Article article, CancellationToken cancellationToken);

    Task DeleteAsync(Article article, CancellationToken cancellationToken);
}
