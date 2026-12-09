using BlogHub.Application.Comments.Models;
using BlogHub.Application.Tags.Models;

namespace BlogHub.Application.Articles.Models;

public sealed record ArticleDetails(
    Guid Id,
    Guid UserId,
    string Title,
    string? Details,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    string Author,
    IReadOnlyList<TagDto> Tags,
    IReadOnlyList<CommentDto> Comments);
