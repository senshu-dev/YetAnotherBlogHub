using BlogHub.Api.Contracts;
using BlogHub.Api.Filters;
using BlogHub.Application.Articles.Commands.CreateArticle;
using BlogHub.Application.Articles.Commands.DeleteArticle;
using BlogHub.Application.Articles.Commands.UpdateArticle;
using BlogHub.Application.Articles.Models;
using BlogHub.Application.Articles.Queries.GetUserArticles;
using BlogHub.Application.Comments.Commands.CreateComment;
using BlogHub.Application.Comments.Commands.DeleteComment;
using BlogHub.Application.Common.Models;
using BlogHub.Application.Tags.Commands.LinkTag;
using BlogHub.Application.Tags.Commands.UnlinkTag;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub.Api.Controllers;

[Authorize]
public sealed class MyArticlesController : BaseController
{
    public MyArticlesController(IMediator mediator) : base(mediator) { }

    [HttpGet("my-articles")]
    public async Task<ActionResult<PagedResult<ArticleListItem>>> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDirection = "desc",
        CancellationToken cancellationToken = default)
    {
        var response = await Mediator.Send(
            new GetUserArticlesQuery(UserId, page, size, search, sortBy, sortDirection),
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("article/create")]
    [CacheInvalidation("articles")]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreateArticleRequest request,
        CancellationToken cancellationToken)
    {
        var id = await Mediator.Send(
            new CreateArticleCommand(UserId, request.Title, request.Details),
            cancellationToken);

        return Created($"/api/article/{id}", id);
    }

    [HttpPut("article/{id:guid}/update")]
    [CacheInvalidation("articles")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateArticleRequest request,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new UpdateArticleCommand(id, UserId, request.Title, request.Details),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("article/{id:guid}/delete")]
    [CacheInvalidation("articles")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteArticleCommand(id, UserId), cancellationToken);

        return NoContent();
    }

    [HttpPost("article/{id:guid}/comments")]
    [CacheInvalidation("articles")]
    public async Task<ActionResult<Guid>> CreateComment(
        Guid id,
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var commentId = await Mediator.Send(
            new CreateCommentCommand(UserId, id, request.Content),
            cancellationToken);

        return Created($"/api/article/{id}", commentId);
    }

    [HttpDelete("article/{id:guid}/comments/{commentId:guid}")]
    [CacheInvalidation("articles")]
    public async Task<IActionResult> DeleteComment(
        Guid id,
        Guid commentId,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteCommentCommand(commentId, id, UserId),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("article/{id:guid}/tags")]
    [CacheInvalidation("articles", "tags")]
    public async Task<ActionResult<Guid>> LinkTag(
        Guid id,
        [FromBody] LinkTagRequest request,
        CancellationToken cancellationToken)
    {
        var linkId = await Mediator.Send(
            new LinkTagCommand(UserId, id, request.TagId),
            cancellationToken);

        return Created($"/api/article/{id}", linkId);
    }

    [HttpDelete("article/{id:guid}/tags/{tagId:guid}")]
    [CacheInvalidation("articles", "tags")]
    public async Task<IActionResult> UnlinkTag(
        Guid id,
        Guid tagId,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(new UnlinkTagCommand(UserId, id, tagId), cancellationToken);

        return NoContent();
    }
}
