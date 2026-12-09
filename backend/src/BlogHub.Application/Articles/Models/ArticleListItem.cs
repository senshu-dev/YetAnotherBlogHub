using BlogHub.Application.Tags.Models;

namespace BlogHub.Application.Articles.Models;

public sealed record ArticleListItem(
    Guid Id,
    Guid UserId,
    string Title,
    string? Details,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    string Author,
    IReadOnlyList<TagDto> Tags);
