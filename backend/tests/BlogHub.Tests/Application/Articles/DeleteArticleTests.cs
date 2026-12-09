using BlogHub.Application.Articles.Commands.DeleteArticle;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;

namespace BlogHub.Tests.Application.Articles;

public sealed class DeleteArticleTests
{
    [Fact]
    public async Task Handle_WhenOwner_DeletesArticle()
    {
        var userId = Guid.NewGuid();
        var article = TestData.NewArticle(userId);
        var repository = A.Fake<IArticleRepository>();

        A.CallTo(() => repository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        var handler = new DeleteArticleCommandHandler(repository);

        var id = await handler.Handle(
            new DeleteArticleCommand(article.Id, userId),
            CancellationToken.None);

        id.Should().Be(article.Id);

        A.CallTo(() => repository.DeleteAsync(article, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_WhenNotOwner_ThrowsNotFound()
    {
        var article = TestData.NewArticle(Guid.NewGuid());
        var repository = A.Fake<IArticleRepository>();

        A.CallTo(() => repository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        var handler = new DeleteArticleCommandHandler(repository);

        var act = () => handler.Handle(
            new DeleteArticleCommand(article.Id, Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();

        A.CallTo(() => repository.DeleteAsync(A<Article>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }
}
