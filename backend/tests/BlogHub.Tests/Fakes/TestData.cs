namespace BlogHub.Tests.Fakes;

internal static class TestData
{
    public static readonly DateTimeOffset Now =
        new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public static User NewUser(Guid? id = null, string name = "alice") =>
        User.Create(id ?? Guid.NewGuid(), name);

    public static Article NewArticle(
        Guid userId,
        string title = "A sufficiently long title",
        string? details = "Some details") =>
        Article.Create(userId, title, details, Now);

    public static Tag NewTag(Guid userId, string name = "dotnet") =>
        Tag.Create(userId, name);

    public static Comment NewComment(
        Guid userId,
        Guid articleId,
        string content = "Nice post") =>
        Comment.Create(userId, articleId, content, Now);
}
