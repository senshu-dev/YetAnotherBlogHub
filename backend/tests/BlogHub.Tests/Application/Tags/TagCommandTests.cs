using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Tags.Commands.CreateTag;
using BlogHub.Application.Tags.Commands.DeleteTag;
using BlogHub.Application.Tags.Commands.LinkTag;
using BlogHub.Application.Tags.Commands.UnlinkTag;

namespace BlogHub.Tests.Application.Tags;

public sealed class TagCommandTests
{
    [Fact]
    public async Task CreateTag_WhenNameIsUnique_AddsTag()
    {
        var repository = A.Fake<ITagRepository>();
        var userId = Guid.NewGuid();

        A.CallTo(() => repository.ExistsAsync(userId, "dotnet", A<CancellationToken>._))
            .Returns(false);

        var handler = new CreateTagCommandHandler(repository);

        var id = await handler.Handle(
            new CreateTagCommand(userId, "  dotnet  "),
            CancellationToken.None);

        id.Should().NotBeEmpty();

        A.CallTo(() => repository.AddAsync(
                A<Tag>.That.Matches(tag => tag.UserId == userId && tag.Name == "dotnet"),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task CreateTag_WhenNameExists_ThrowsConflict()
    {
        var repository = A.Fake<ITagRepository>();
        var userId = Guid.NewGuid();

        A.CallTo(() => repository.ExistsAsync(userId, "dotnet", A<CancellationToken>._))
            .Returns(true);

        var handler = new CreateTagCommandHandler(repository);

        var act = () => handler.Handle(
            new CreateTagCommand(userId, "dotnet"),
            CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task DeleteTag_WhenOwner_DeletesTag()
    {
        var userId = Guid.NewGuid();
        var tag = TestData.NewTag(userId);
        var repository = A.Fake<ITagRepository>();

        A.CallTo(() => repository.GetAsync(tag.Id, A<CancellationToken>._))
            .Returns(tag);

        var handler = new DeleteTagCommandHandler(repository);

        var id = await handler.Handle(
            new DeleteTagCommand(tag.Id, userId),
            CancellationToken.None);

        id.Should().Be(tag.Id);

        A.CallTo(() => repository.DeleteAsync(tag, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task LinkTag_WhenTagAndArticleBelongToUser_AddsLink()
    {
        var userId = Guid.NewGuid();
        var tag = TestData.NewTag(userId);
        var article = TestData.NewArticle(userId);

        var articleRepository = A.Fake<IArticleRepository>();
        var tagRepository = A.Fake<ITagRepository>();
        var linkRepository = A.Fake<IArticleTagRepository>();

        A.CallTo(() => tagRepository.GetAsync(tag.Id, A<CancellationToken>._))
            .Returns(tag);

        A.CallTo(() => articleRepository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        A.CallTo(() => linkRepository.GetAsync(article.Id, tag.Id, A<CancellationToken>._))
            .Returns((ArticleTag?)null);

        var handler = new LinkTagCommandHandler(
            articleRepository,
            tagRepository,
            linkRepository);

        var id = await handler.Handle(
            new LinkTagCommand(userId, article.Id, tag.Id),
            CancellationToken.None);

        id.Should().NotBeEmpty();

        A.CallTo(() => linkRepository.AddAsync(
                A<ArticleTag>.That.Matches(link =>
                    link.ArticleId == article.Id && link.TagId == tag.Id),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task LinkTag_WhenTagBelongsToAnotherUser_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var tag = TestData.NewTag(Guid.NewGuid());
        var article = TestData.NewArticle(userId);

        var articleRepository = A.Fake<IArticleRepository>();
        var tagRepository = A.Fake<ITagRepository>();
        var linkRepository = A.Fake<IArticleTagRepository>();

        A.CallTo(() => tagRepository.GetAsync(tag.Id, A<CancellationToken>._))
            .Returns(tag);

        var handler = new LinkTagCommandHandler(
            articleRepository,
            tagRepository,
            linkRepository);

        var act = () => handler.Handle(
            new LinkTagCommand(userId, article.Id, tag.Id),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UnlinkTag_WhenLinkExists_RemovesLink()
    {
        var userId = Guid.NewGuid();
        var tag = TestData.NewTag(userId);
        var article = TestData.NewArticle(userId);
        var link = ArticleTag.Create(article.Id, tag.Id);

        var articleRepository = A.Fake<IArticleRepository>();
        var tagRepository = A.Fake<ITagRepository>();
        var linkRepository = A.Fake<IArticleTagRepository>();

        A.CallTo(() => tagRepository.GetAsync(tag.Id, A<CancellationToken>._))
            .Returns(tag);

        A.CallTo(() => articleRepository.GetAsync(article.Id, A<CancellationToken>._))
            .Returns(article);

        A.CallTo(() => linkRepository.GetAsync(article.Id, tag.Id, A<CancellationToken>._))
            .Returns(link);

        var handler = new UnlinkTagCommandHandler(
            articleRepository,
            tagRepository,
            linkRepository);

        var id = await handler.Handle(
            new UnlinkTagCommand(userId, article.Id, tag.Id),
            CancellationToken.None);

        id.Should().Be(link.Id);

        A.CallTo(() => linkRepository.DeleteAsync(link, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }
}
