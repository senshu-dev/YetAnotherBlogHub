using BlogHub.Application.Comments.Commands.CreateComment;
using BlogHub.Application.Comments.Commands.DeleteComment;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using Microsoft.Extensions.Time.Testing;

namespace BlogHub.Tests.Application.Comments;

public sealed class CommentCommandTests
{
    [Fact]
    public async Task CreateComment_WhenArticleExists_AddsComment()
    {
        var userId = Guid.NewGuid();
        var article = TestData.NewArticle(Guid.NewGuid());
        var commentRepository = A.Fake<ICommentRepository>();
        var articleRepository = A.Fake<IArticleRepository>();

        A.CallTo(() => articleRepository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        var handler = new CreateCommentCommandHandler(
            commentRepository,
            articleRepository,
            new FakeTimeProvider(TestData.Now));

        var id = await handler.Handle(
            new CreateCommentCommand(userId, article.Id, "  A useful comment  "),
            CancellationToken.None);

        id.Should().NotBeEmpty();

        A.CallTo(() => commentRepository.AddAsync(
                A<Comment>.That.Matches(comment =>
                    comment.UserId == userId &&
                    comment.ArticleId == article.Id &&
                    comment.Content == "A useful comment" &&
                    comment.CreatedAt == TestData.Now),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task CreateComment_WhenArticleMissing_ThrowsNotFound()
    {
        var articleRepository = A.Fake<IArticleRepository>();

        A.CallTo(() => articleRepository.GetAsync(A<Guid>._, A<CancellationToken>._))
            .Returns((Article?)null);

        var handler = new CreateCommentCommandHandler(
            A.Fake<ICommentRepository>(),
            articleRepository,
            new FakeTimeProvider(TestData.Now));

        var act = () => handler.Handle(
            new CreateCommentCommand(Guid.NewGuid(), Guid.NewGuid(), "Comment"),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteComment_WhenOwner_DeletesComment()
    {
        var userId = Guid.NewGuid();
        var articleId = Guid.NewGuid();
        var comment = TestData.NewComment(userId, articleId);
        var repository = A.Fake<ICommentRepository>();

        A.CallTo(() => repository.GetAsync(comment.Id, A<CancellationToken>._))
            .Returns(comment);

        var handler = new DeleteCommentCommandHandler(repository);

        var id = await handler.Handle(
            new DeleteCommentCommand(comment.Id, articleId, userId),
            CancellationToken.None);

        id.Should().Be(comment.Id);

        A.CallTo(() => repository.DeleteAsync(comment, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task DeleteComment_WhenNotOwner_ThrowsNotFound()
    {
        var articleId = Guid.NewGuid();
        var comment = TestData.NewComment(Guid.NewGuid(), articleId);
        var repository = A.Fake<ICommentRepository>();

        A.CallTo(() => repository.GetAsync(comment.Id, A<CancellationToken>._))
            .Returns(comment);

        var handler = new DeleteCommentCommandHandler(repository);

        var act = () => handler.Handle(
            new DeleteCommentCommand(comment.Id, articleId, Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
