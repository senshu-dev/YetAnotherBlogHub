using BlogHub.Application.Tags.Models;
using BlogHub.Application.Tags.Queries.GetTags;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace BlogHub.Api.Controllers;

public sealed class TagsController : BaseController
{
    public TagsController(IMediator mediator) : base(mediator) { }

    [HttpGet("tags")]
    [OutputCache(PolicyName = "tags")]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new GetTagsQuery(), cancellationToken);

        return Ok(response);
    }
}
