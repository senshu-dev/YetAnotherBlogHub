using BlogHub.Application.Articles.Models;
using BlogHub.Application.Articles.Queries.GetArticle;
using BlogHub.Application.Articles.Queries.GetArticles;
using BlogHub.Application.Comments.Models;
using BlogHub.Application.Comments.Queries.GetArticleComments;
using BlogHub.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace BlogHub.Api.Controllers;

public sealed class ArticlesController : BaseController
{
    public ArticlesController(IMediator mediator) : base(mediator) { }

    [HttpGet("articles")]
    [OutputCache(PolicyName = "articles")]
    public async Task<ActionResult<PagedResult<ArticleListItem>>> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortDirection = "desc",
        CancellationToken cancellationToken = default)
    {
        var response = await Mediator.Send(
            new GetArticlesQuery(page, size, search, sortBy, sortDirection),
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("article/{id:guid}")]
    [OutputCache(PolicyName = "articles")]
    public async Task<ActionResult<ArticleDetails>> Get(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new GetArticleQuery(id), cancellationToken);

        return Ok(response);
    }

    [HttpGet("article/{id:guid}/comments")]
    [OutputCache(PolicyName = "articles")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetComments(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(
            new GetArticleCommentsQuery(id),
            cancellationToken);

        return Ok(response);
    }
}
