namespace BlogHub.Domain.Entities;

public sealed class Comment
{
    private Comment() { }

    private Comment(Guid id, Guid userId, Guid articleId, string content, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        ArticleId = articleId;
        Content = content;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid ArticleId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    public Article Article { get; private set; } = null!;

    public static Comment Create(Guid userId, Guid articleId, string content, DateTimeOffset now) =>
        new(Guid.CreateVersion7(), userId, articleId, content, now);
}
