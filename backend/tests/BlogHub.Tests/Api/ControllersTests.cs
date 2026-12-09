using BlogHub.Api.Contracts;
using BlogHub.Api.Controllers;
using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Models;
using BlogHub.Application.Tags.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace BlogHub.Tests.Api;

public sealed class ControllersTests
{
    [Fact]
    public async Task CreateArticle_ThenList_ReturnsCreatedArticle()
    {
        using var provider = ControllerFactory.CreateProvider();
        using var scope = provider.CreateScope();
        var userId = Guid.NewGuid();

        var myArticles = scope.ServiceProvider.GetRequiredService<MyArticlesController>();
        ControllerFactory.SetUser(myArticles, userId);

        var createResult = await myArticles.Create(
            new CreateArticleRequest("A valid article title", "Details"),
            CancellationToken.None);

        var created = createResult.Result.Should().BeOfType<CreatedResult>().Subject;
        var articleId = created.Value.Should().BeOfType<Guid>().Subject;

        var articles = scope.ServiceProvider.GetRequiredService<ArticlesController>();

        var listResult = await articles.GetAll(
            page: 0,
            size: 10,
            search: null,
            sortBy: "createdAt",
            sortDirection: "desc",
            cancellationToken: CancellationToken.None);

        var ok = listResult.Result.Should().BeOfType<OkObjectResult>().Subject;
        var page = ok.Value.Should().BeOfType<PagedResult<ArticleListItem>>().Subject;

        page.Total.Should().Be(1);
        page.Items.Should().ContainSingle(article => article.Id == articleId);
    }

    [Fact]
    public async Task UpdateArticle_WhenUserIsNotOwner_ThrowsNotFound()
    {
        using var provider = ControllerFactory.CreateProvider();
        using var scope = provider.CreateScope();

        var ownerId = Guid.NewGuid();
        var ownerController = scope.ServiceProvider.GetRequiredService<MyArticlesController>();
        ControllerFactory.SetUser(ownerController, ownerId);

        var createResult = await ownerController.Create(
            new CreateArticleRequest("A valid article title", null),
            CancellationToken.None);

        var created = createResult.Result.Should().BeOfType<CreatedResult>().Subject;
        var articleId = created.Value.Should().BeOfType<Guid>().Subject;

        var otherController = scope.ServiceProvider.GetRequiredService<MyArticlesController>();
        ControllerFactory.SetUser(otherController, Guid.NewGuid());

        var act = async () => await otherController.Update(
            articleId,
            new UpdateArticleRequest("Updated article title", null),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Tags_CreateAndList_ReturnsUserTag()
    {
        using var provider = ControllerFactory.CreateProvider();
        using var scope = provider.CreateScope();
        var userId = Guid.NewGuid();

        var myTags = scope.ServiceProvider.GetRequiredService<MyTagsController>();
        ControllerFactory.SetUser(myTags, userId);

        var createResult = await myTags.Create(
            new CreateTagRequest("dotnet"),
            CancellationToken.None);

        createResult.Result.Should().BeOfType<CreatedResult>();

        var tags = scope.ServiceProvider.GetRequiredService<TagsController>();

        var listResult = await tags.GetAll(CancellationToken.None);

        var ok = listResult.Result.Should().BeOfType<OkObjectResult>().Subject;
        var values = ok.Value.Should().BeAssignableTo<IReadOnlyList<TagDto>>().Subject;

        values.Should().ContainSingle(tag => tag.Name == "dotnet");
    }
}
