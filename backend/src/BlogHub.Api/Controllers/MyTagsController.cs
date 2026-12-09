using BlogHub.Api.Contracts;
using BlogHub.Api.Filters;
using BlogHub.Application.Tags.Commands.CreateTag;
using BlogHub.Application.Tags.Commands.DeleteTag;
using BlogHub.Application.Tags.Models;
using BlogHub.Application.Tags.Queries.GetUserTags;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub.Api.Controllers;

[Authorize]
public sealed class MyTagsController : BaseController
{
    public MyTagsController(IMediator mediator) : base(mediator) { }

    [HttpGet("my-tags")]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new GetUserTagsQuery(UserId), cancellationToken);

        return Ok(response);
    }

    [HttpPost("tag/create")]
    [CacheInvalidation("tags", "articles")]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreateTagRequest request,
        CancellationToken cancellationToken)
    {
        var id = await Mediator.Send(
            new CreateTagCommand(UserId, request.Name),
            cancellationToken);

        return Created($"/api/tags", id);
    }

    [HttpDelete("tag/{id:guid}/delete")]
    [CacheInvalidation("tags", "articles")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteTagCommand(id, UserId), cancellationToken);

        return NoContent();
    }
}
