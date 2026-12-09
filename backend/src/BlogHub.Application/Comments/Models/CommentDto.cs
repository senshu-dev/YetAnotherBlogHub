namespace BlogHub.Application.Comments.Models;

public sealed record CommentDto(
    Guid Id,
    Guid UserId,
    string Author,
    string Content,
    DateTimeOffset CreatedAt);
