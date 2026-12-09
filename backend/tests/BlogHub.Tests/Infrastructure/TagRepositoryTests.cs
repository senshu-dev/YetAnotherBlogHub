using BlogHub.Infrastructure.Persistence;
using BlogHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Tests.Infrastructure;

public sealed class TagRepositoryTests
{
    [Fact]
    public async Task ListByArticleIdsAsync_GroupsTagsByArticle()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser();
        var article = Article.Create(user.Id, "An article with tags", null, TestData.Now);
        var otherArticle = Article.Create(user.Id, "Another article", null, TestData.Now);
        var dotnet = Tag.Create(user.Id, "dotnet");
        var angular = Tag.Create(user.Id, "angular");

        dbContext.Users.Add(user);
        dbContext.Articles.AddRange(article, otherArticle);
        dbContext.Tags.AddRange(dotnet, angular);
        dbContext.ArticleTags.AddRange(
            ArticleTag.Create(article.Id, dotnet.Id),
            ArticleTag.Create(article.Id, angular.Id));
        await dbContext.SaveChangesAsync();

        var repository = new TagRepository(dbContext);

        var result = await repository.ListByArticleIdsAsync(
            [article.Id, otherArticle.Id],
            CancellationToken.None);

        result.Keys.Should().Contain(article.Id);
        result[article.Id].Select(tag => tag.Name).Should().BeEquivalentTo(new[] { "angular", "dotnet" });
        result.Keys.Should().NotContain(otherArticle.Id);
    }

    [Fact]
    public async Task ExistsAsync_IsCaseInsensitive()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser();
        var tag = Tag.Create(user.Id, "dotnet");

        dbContext.Users.Add(user);
        dbContext.Tags.Add(tag);
        await dbContext.SaveChangesAsync();

        var repository = new TagRepository(dbContext);

        var exists = await repository.ExistsAsync(user.Id, "DotNet", CancellationToken.None);

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ListAsync_FiltersByUserAndOrdersByName()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser();
        var otherUser = TestData.NewUser();

        dbContext.Users.AddRange(user, otherUser);
        dbContext.Tags.AddRange(
            Tag.Create(user.Id, "zebra"),
            Tag.Create(user.Id, "alpha"),
            Tag.Create(otherUser.Id, "beta"));
        await dbContext.SaveChangesAsync();

        var repository = new TagRepository(dbContext);

        var result = await repository.ListAsync(user.Id, CancellationToken.None);

        result.Select(tag => tag.Name).Should().ContainInOrder("alpha", "zebra");
    }

    private static BlogHubDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BlogHubDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BlogHubDbContext(options);
    }
}
