using BlogHub.Application.Articles.Queries.GetArticle;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;

namespace BlogHub.Tests.Application.Articles;

public sealed class GetArticleTests
{
    [Fact]
    public async Task Handle_WithArticle_ReturnsDetailsWithAuthorTagsAndComments()
    {
        var author = TestData.NewUser(name: "alice");
        var commenter = TestData.NewUser(name: "bob");
        var article = TestData.NewArticle(author.Id, "A detailed article", "Body");
        var tag = TestData.NewTag(author.Id, "dotnet");
        var comment = TestData.NewComment(commenter.Id, article.Id, "Useful");

        var articleRepository = A.Fake<IArticleRepository>();
        var userRepository = A.Fake<IUserRepository>();
        var tagRepository = A.Fake<ITagRepository>();
        var commentRepository = A.Fake<ICommentRepository>();

        A.CallTo(() => articleRepository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        A.CallTo(() => tagRepository.ListByArticleIdAsync(article.Id, A<CancellationToken>._))
            .Returns(new[] { tag });

        A.CallTo(() => commentRepository.ListByArticleIdAsync(article.Id, A<CancellationToken>._))
            .Returns(new[] { comment });

        A.CallTo(() => userRepository.GetByIdsAsync(
                A<IReadOnlyCollection<Guid>>._,
                A<CancellationToken>._))
            .Returns(new Dictionary<Guid, User>
            {
                [author.Id] = author,
                [commenter.Id] = commenter
            });

        var handler = new GetArticleQueryHandler(
            articleRepository,
            userRepository,
            tagRepository,
            commentRepository);

        var result = await handler.Handle(
            new GetArticleQuery(article.Id),
            CancellationToken.None);

        result.Id.Should().Be(article.Id);
        result.UserId.Should().Be(author.Id);
        result.Author.Should().Be("alice");
        result.Tags.Should().ContainSingle(tagDto => tagDto.Name == "dotnet");
        result.Comments.Should().ContainSingle(commentDto =>
            commentDto.Author == "bob" && commentDto.Content == "Useful");
    }

    [Fact]
    public async Task Handle_WhenArticleMissing_ThrowsNotFound()
    {
        var articleRepository = A.Fake<IArticleRepository>();

        A.CallTo(() => articleRepository.GetAsync(A<Guid>._, A<CancellationToken>._))
            .Returns((Article?)null);

        var handler = new GetArticleQueryHandler(
            articleRepository,
            A.Fake<IUserRepository>(),
            A.Fake<ITagRepository>(),
            A.Fake<ICommentRepository>());

        var act = () => handler.Handle(
            new GetArticleQuery(Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
