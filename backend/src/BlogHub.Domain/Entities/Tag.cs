namespace BlogHub.Domain.Entities;

public sealed class Tag
{
    private Tag() { }

    private Tag(Guid id, Guid userId, string name)
    {
        Id = id;
        UserId = userId;
        Name = name;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public ICollection<ArticleTag> Articles { get; private set; } = new List<ArticleTag>();

    public static Tag Create(Guid userId, string name) =>
        new(Guid.CreateVersion7(), userId, name);
}
