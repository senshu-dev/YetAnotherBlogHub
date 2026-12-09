using BlogHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogHub.Infrastructure.Persistence.Configurations;

internal sealed class ArticleTagConfiguration : IEntityTypeConfiguration<ArticleTag>
{
    public void Configure(EntityTypeBuilder<ArticleTag> builder)
    {
        builder.ToTable("article_tags");
        builder.HasKey(link => link.Id);

        builder.Property(link => link.Id).ValueGeneratedNever();

        builder.HasIndex(link => new { link.ArticleId, link.TagId }).IsUnique();

        builder.HasOne(link => link.Article)
            .WithMany(article => article.Tags)
            .HasForeignKey(link => link.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(link => link.Tag)
            .WithMany(tag => tag.Articles)
            .HasForeignKey(link => link.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
