namespace BlogHub.Domain.Entities;

public sealed class ArticleTag
{
    private ArticleTag() { }

    private ArticleTag(Guid id, Guid articleId, Guid tagId)
    {
        Id = id;
        ArticleId = articleId;
        TagId = tagId;
    }

    public Guid Id { get; private set; }
    public Guid ArticleId { get; private set; }
    public Guid TagId { get; private set; }

    public Article Article { get; private set; } = null!;
    public Tag Tag { get; private set; } = null!;

    public static ArticleTag Create(Guid articleId, Guid tagId) =>
        new(Guid.CreateVersion7(), articleId, tagId);
}
