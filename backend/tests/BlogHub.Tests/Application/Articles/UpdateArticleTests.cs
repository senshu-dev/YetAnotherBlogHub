using BlogHub.Application.Articles.Commands.UpdateArticle;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace BlogHub.Tests.Application.Articles;

public sealed class UpdateArticleTests
{
    [Fact]
    public async Task Handle_WhenOwner_UpdatesArticle()
    {
        var userId = Guid.NewGuid();
        var article = TestData.NewArticle(userId);
        var repository = A.Fake<IArticleRepository>();
        var timeProvider = new FakeTimeProvider(TestData.Now.AddHours(1));

        A.CallTo(() => repository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        var handler = new UpdateArticleCommandHandler(repository, timeProvider);

        var id = await handler.Handle(
            new UpdateArticleCommand(article.Id, userId, "  Updated title  ", "  new details  "),
            CancellationToken.None);

        id.Should().Be(article.Id);
        article.Title.Should().Be("Updated title");
        article.Details.Should().Be("new details");
        article.UpdatedAt.Should().Be(TestData.Now.AddHours(1));

        A.CallTo(() => repository.UpdateAsync(article, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_WhenNotOwner_ThrowsNotFound()
    {
        var article = TestData.NewArticle(Guid.NewGuid());
        var repository = A.Fake<IArticleRepository>();

        A.CallTo(() => repository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        var handler = new UpdateArticleCommandHandler(
            repository,
            new FakeTimeProvider(TestData.Now));

        var act = () => handler.Handle(
            new UpdateArticleCommand(article.Id, Guid.NewGuid(), "Updated title", null),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WhenArticleMissing_ThrowsNotFound()
    {
        var repository = A.Fake<IArticleRepository>();

        A.CallTo(() => repository.GetAsync(A<Guid>._, A<CancellationToken>._))
            .Returns((Article?)null);

        var handler = new UpdateArticleCommandHandler(
            repository,
            new FakeTimeProvider(TestData.Now));

        var act = () => handler.Handle(
            new UpdateArticleCommand(Guid.NewGuid(), Guid.NewGuid(), "Updated title", null),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
