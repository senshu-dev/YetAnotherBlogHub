using BlogHub.Application.Articles.Models;
using BlogHub.Application.Comments.Models;
using BlogHub.Application.Tags.Models;
using BlogHub.Domain.Entities;

namespace BlogHub.Application.Common.Mapping;

public static class MappingExtensions
{
    public static TagDto ToDto(this Tag tag) => new(tag.Id, tag.Name);

    public static CommentDto ToDto(this Comment comment, string author) =>
        new(comment.Id, comment.UserId, author, comment.Content, comment.CreatedAt);

    public static ArticleListItem ToListItem(
        this Article article,
        string author,
        IReadOnlyList<Tag> tags) =>
        new(
            article.Id,
            article.UserId,
            article.Title,
            article.Details,
            article.CreatedAt,
            article.UpdatedAt,
            author,
            tags.Select(tag => tag.ToDto()).ToArray());

    public static ArticleDetails ToDetails(
        this Article article,
        string author,
        IReadOnlyList<Tag> tags,
        IReadOnlyList<Comment> comments,
        IReadOnlyDictionary<Guid, User> users) =>
        new(
            article.Id,
            article.UserId,
            article.Title,
            article.Details,
            article.CreatedAt,
            article.UpdatedAt,
            author,
            tags.Select(tag => tag.ToDto()).ToArray(),
            comments
                .Select(comment => comment.ToDto(
                    users.TryGetValue(comment.UserId, out var user) ? user.Name : "deleted user"))
                .ToArray());
}
