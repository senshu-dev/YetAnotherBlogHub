using BlogHub.Application.Common.Models;
using BlogHub.Infrastructure.Persistence;
using BlogHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Tests.Infrastructure;

public sealed class ArticleRepositoryTests
{
    [Fact]
    public async Task ListAsync_FiltersByUserAndSearchAndSorts()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser(name: "alice");
        var otherUser = TestData.NewUser(name: "bob");

        var first = Article.Create(user.Id, "First article", "Alpha", TestData.Now);
        var second = Article.Create(user.Id, "Second article", "Beta", TestData.Now.AddDays(1));
        var third = Article.Create(otherUser.Id, "Third article", "Gamma", TestData.Now.AddDays(2));

        dbContext.Users.AddRange(user, otherUser);
        dbContext.Articles.AddRange(first, second, third);
        await dbContext.SaveChangesAsync();

        var repository = new ArticleRepository(dbContext);

        var result = await repository.ListAsync(
            page: 0,
            size: 10,
            search: "second",
            sortBy: "title",
            sortDirection: "asc",
            userId: user.Id,
            CancellationToken.None);

        result.Total.Should().Be(1);
        result.Items.Should().ContainSingle(article => article.Id == second.Id);
    }

    [Fact]
    public async Task ListAsync_PagesAndSortsByCreatedAt()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser();

        var articles = Enumerable
            .Range(0, 3)
            .Select(index => Article.Create(
                user.Id,
                $"Article number {index}",
                null,
                TestData.Now.AddDays(index)))
            .ToArray();

        dbContext.Users.Add(user);
        dbContext.Articles.AddRange(articles);
        await dbContext.SaveChangesAsync();

        var repository = new ArticleRepository(dbContext);

        var result = await repository.ListAsync(
            page: 1,
            size: 2,
            search: null,
            sortBy: "createdAt",
            sortDirection: "asc",
            userId: null,
            CancellationToken.None);

        result.Total.Should().Be(3);
        result.Items.Should().ContainSingle();
        result.Items[0].Id.Should().Be(articles[2].Id);
    }

    [Fact]
    public async Task GetAsync_ReturnsArticle()
    {
        await using var dbContext = CreateContext();
        var user = TestData.NewUser();
        var article = Article.Create(user.Id, "A stored article", null, TestData.Now);

        dbContext.Users.Add(user);
        dbContext.Articles.Add(article);
        await dbContext.SaveChangesAsync();

        var repository = new ArticleRepository(dbContext);

        var result = await repository.GetAsync(article.Id, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Title.Should().Be("A stored article");
    }

    private static BlogHubDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BlogHubDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BlogHubDbContext(options);
    }
}
