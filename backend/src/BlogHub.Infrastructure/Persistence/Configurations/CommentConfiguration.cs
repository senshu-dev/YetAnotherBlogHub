using BlogHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlogHub.Infrastructure.Persistence.Configurations;

internal sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments");
        builder.HasKey(comment => comment.Id);

        builder.Property(comment => comment.Id).ValueGeneratedNever();
        builder.Property(comment => comment.Content).HasMaxLength(1000).IsRequired();
        builder.Property(comment => comment.CreatedAt).IsRequired();

        builder.HasIndex(comment => new { comment.ArticleId, comment.CreatedAt });

        builder.HasOne(comment => comment.Article)
            .WithMany(article => article.Comments)
            .HasForeignKey(comment => comment.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(comment => comment.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
