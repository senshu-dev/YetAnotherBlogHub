using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub.Api.Controllers;

[ApiController]
[Route("api")]
public abstract class BaseController : ControllerBase
{
    protected IMediator Mediator { get; }

    protected BaseController(IMediator mediator) => Mediator = mediator;

    protected Guid UserId
    {
        get
        {
            var value = User.FindFirstValue("sub")
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new InvalidOperationException("Authenticated user id is missing.");
        }
    }
}
