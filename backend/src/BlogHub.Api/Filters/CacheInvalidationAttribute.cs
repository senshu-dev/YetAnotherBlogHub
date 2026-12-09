using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OutputCaching;

namespace BlogHub.Api.Filters;

[AttributeUsage(AttributeTargets.Method)]
public sealed class CacheInvalidationAttribute : Attribute, IAsyncActionFilter
{
    private readonly string[] _tags;

    public CacheInvalidationAttribute(params string[] tags) => _tags = tags;

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var executed = await next();

        if (executed.Exception is not null ||
            executed.HttpContext.Response.StatusCode >= 400)
        {
            return;
        }

        var store = executed.HttpContext.RequestServices.GetService<IOutputCacheStore>();

        if (store is null)
            return;

        foreach (var tag in _tags)
            await store.EvictByTagAsync(tag, executed.HttpContext.RequestAborted);
    }
}
