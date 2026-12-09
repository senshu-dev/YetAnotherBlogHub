using BlogHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogHub.Infrastructure.Persistence.Configurations;

internal sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("articles");
        builder.HasKey(article => article.Id);

        builder.Property(article => article.Id).ValueGeneratedNever();
        builder.Property(article => article.Title).HasMaxLength(100).IsRequired();
        builder.Property(article => article.Details).HasMaxLength(5000);
        builder.Property(article => article.CreatedAt).IsRequired();

        builder.HasIndex(article => article.CreatedAt);
        builder.HasIndex(article => new { article.UserId, article.CreatedAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(article => article.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(article => article.Comments)
            .WithOne(comment => comment.Article)
            .HasForeignKey(comment => comment.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(article => article.Tags)
            .WithOne(link => link.Article)
            .HasForeignKey(link => link.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
