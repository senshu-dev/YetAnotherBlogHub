using System.Security.Claims;
using BlogHub.Api.Controllers;
using BlogHub.Application;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Infrastructure.Persistence;
using BlogHub.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace BlogHub.Tests.Api;

internal static class ControllerFactory
{
    public static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddApplication();

        services.AddDbContext<BlogHubDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IArticleTagRepository, ArticleTagRepository>();

        services.AddSingleton<TimeProvider>(new FakeTimeProvider(TestData.Now));

        services.AddScoped<ArticlesController>();
        services.AddScoped<MyArticlesController>();
        services.AddScoped<TagsController>();
        services.AddScoped<MyTagsController>();

        return services.BuildServiceProvider();
    }

    public static void SetUser(ControllerBase controller, Guid userId)
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim("sub", userId.ToString())
                ], "test"))
            }
        };
    }
}
