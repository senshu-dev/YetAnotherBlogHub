using BlogHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogHub.Infrastructure.Persistence;

public sealed class BlogHubDbContext(DbContextOptions<BlogHubDbContext> options)
    : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ArticleTag> ArticleTags => Set<ArticleTag>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlogHubDbContext).Assembly);
    }
}
