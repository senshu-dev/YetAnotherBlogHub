using BlogHub.Application.Articles.Commands.CreateArticle;
using BlogHub.Application.Common.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace BlogHub.Tests.Application.Articles;

public sealed class CreateArticleTests
{
    [Fact]
    public async Task Handle_WithValidData_AddsArticleAndReturnsId()
    {
        var repository = A.Fake<IArticleRepository>();
        var timeProvider = new FakeTimeProvider(TestData.Now);
        var handler = new CreateArticleCommandHandler(repository, timeProvider);
        var userId = Guid.NewGuid();

        var id = await handler.Handle(
            new CreateArticleCommand(userId, "  A valid title  ", "  details  "),
            CancellationToken.None);

        id.Should().NotBeEmpty();

        A.CallTo(() => repository.AddAsync(
                A<Article>.That.Matches(article =>
                    article.Id == id &&
                    article.UserId == userId &&
                    article.Title == "A valid title" &&
                    article.Details == "details" &&
                    article.CreatedAt == TestData.Now),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }
}
