using BlogHub.Application.Articles.Queries.GetArticles;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Models;

namespace BlogHub.Tests.Application.Articles;

public sealed class GetArticlesTests
{
    [Fact]
    public async Task Handle_ReturnsPagedArticlesWithAuthorsAndTags()
    {
        var author = TestData.NewUser(name: "alice");
        var first = TestData.NewArticle(author.Id, "First article");
        var second = TestData.NewArticle(author.Id, "Second article");
        var tag = TestData.NewTag(author.Id, "dotnet");

        var articleRepository = A.Fake<IArticleRepository>();
        var userRepository = A.Fake<IUserRepository>();
        var tagRepository = A.Fake<ITagRepository>();

        A.CallTo(() => articleRepository.ListAsync(
                0, 10, null, "createdAt", "desc", null, A<CancellationToken>._))
            .Returns(new PagedResult<Article>([first, second], 0, 10, 2));

        A.CallTo(() => userRepository.GetByIdsAsync(
                A<IReadOnlyCollection<Guid>>._,
                A<CancellationToken>._))
            .Returns(new Dictionary<Guid, User> { [author.Id] = author });

        A.CallTo(() => tagRepository.ListByArticleIdsAsync(
                A<IReadOnlyCollection<Guid>>._,
                A<CancellationToken>._))
            .Returns(new Dictionary<Guid, IReadOnlyList<Tag>>
            {
                [first.Id] = [tag],
                [second.Id] = []
            });

        var handler = new GetArticlesQueryHandler(
            articleRepository,
            userRepository,
            tagRepository);

        var result = await handler.Handle(
            new GetArticlesQuery(0, 10, null, "createdAt", "desc"),
            CancellationToken.None);

        result.Total.Should().Be(2);
        result.Items.Should().HaveCount(2);
        result.Items[0].Author.Should().Be("alice");
        result.Items[0].Tags.Should().ContainSingle(tagDto => tagDto.Name == "dotnet");
        result.Items[1].Tags.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WhenPageIsEmpty_ReturnsEmptyResultWithoutLookups()
    {
        var articleRepository = A.Fake<IArticleRepository>();
        var userRepository = A.Fake<IUserRepository>();
        var tagRepository = A.Fake<ITagRepository>();

        A.CallTo(() => articleRepository.ListAsync(
                A<int>._, A<int>._, A<string?>._, A<string?>._, A<string?>._, A<Guid?>._, A<CancellationToken>._))
            .Returns(new PagedResult<Article>(Array.Empty<Article>(), 2, 10, 0));

        var handler = new GetArticlesQueryHandler(
            articleRepository,
            userRepository,
            tagRepository);

        var result = await handler.Handle(
            new GetArticlesQuery(2, 10, null, null, null),
            CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.Total.Should().Be(0);

        A.CallTo(() => userRepository.GetByIdsAsync(
                A<IReadOnlyCollection<Guid>>._, A<CancellationToken>._))
            .MustNotHaveHappened();

        A.CallTo(() => tagRepository.ListByArticleIdsAsync(
                A<IReadOnlyCollection<Guid>>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }
}
