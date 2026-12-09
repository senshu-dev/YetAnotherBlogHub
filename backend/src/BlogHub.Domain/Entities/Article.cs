namespace BlogHub.Domain.Entities;

public sealed class Article
{
    private Article() { }

    private Article(Guid id, Guid userId, string title, string? details, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Details = details;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Details { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public ICollection<Comment> Comments { get; private set; } = new List<Comment>();
    public ICollection<ArticleTag> Tags { get; private set; } = new List<ArticleTag>();

    public static Article Create(Guid userId, string title, string? details, DateTimeOffset now) =>
        new(Guid.CreateVersion7(), userId, title, details, now);

    public void Update(string title, string? details, DateTimeOffset now)
    {
        Title = title;
        Details = details;
        UpdatedAt = now;
    }
}
