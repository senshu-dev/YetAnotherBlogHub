using BlogHub.Application.Articles.Commands.CreateArticle;
using BlogHub.Application.Articles.Commands.UpdateArticle;
using BlogHub.Application.Articles.Queries.GetArticles;
using BlogHub.Application.Common.Models;
using BlogHub.Application.Tags.Commands.CreateTag;
using FluentValidation.TestHelper;

namespace BlogHub.Tests.Application;

public sealed class ValidationTests
{
    [Fact]
    public void CreateArticle_WithShortTitle_HasValidationError()
    {
        var validator = new CreateArticleCommandValidator();

        var result = validator.TestValidate(
            new CreateArticleCommand(Guid.NewGuid(), "short", null));

        result.ShouldHaveValidationErrorFor(command => command.Title);
    }

    [Fact]
    public void CreateArticle_WithValidData_HasNoValidationErrors()
    {
        var validator = new CreateArticleCommandValidator();

        var result = validator.TestValidate(
            new CreateArticleCommand(Guid.NewGuid(), "A valid article title", "Details"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateArticle_WithEmptyId_HasValidationError()
    {
        var validator = new UpdateArticleCommandValidator();

        var result = validator.TestValidate(
            new UpdateArticleCommand(Guid.Empty, Guid.NewGuid(), "A valid article title", null));

        result.ShouldHaveValidationErrorFor(command => command.Id);
    }

    [Fact]
    public void GetArticles_WithInvalidPagingAndSorting_HasValidationErrors()
    {
        var validator = new GetArticlesQueryValidator();

        var result = validator.TestValidate(
            new GetArticlesQuery(-1, 0, null, "unknown", "sideways"));

        result.ShouldHaveValidationErrorFor(query => query.Page);
        result.ShouldHaveValidationErrorFor(query => query.Size);
        result.ShouldHaveValidationErrorFor(query => query.SortBy);
        result.ShouldHaveValidationErrorFor(query => query.SortDirection);
    }

    [Fact]
    public void CreateTag_WithEmptyName_HasValidationError()
    {
        var validator = new CreateTagCommandValidator();

        var result = validator.TestValidate(new CreateTagCommand(Guid.NewGuid(), " "));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void PagedResult_CalculatesTotalPages()
    {
        var result = new PagedResult<int>([1, 2, 3], 0, 2, 5);

        result.TotalPages.Should().Be(3);
    }
}
