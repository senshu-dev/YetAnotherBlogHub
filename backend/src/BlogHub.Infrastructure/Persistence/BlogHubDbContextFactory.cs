using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlogHub.Infrastructure.Persistence;

public sealed class BlogHubDbContextFactory
    : IDesignTimeDbContextFactory<BlogHubDbContext>
{
    public BlogHubDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Postgres")
            ?? "Host=localhost;Port=5432;Database=bloghub;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<BlogHubDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new BlogHubDbContext(options);
    }
}
