using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Mapping;
using BlogHub.Domain.Entities;

namespace BlogHub.Application.Articles.Queries;

internal static class ArticleListMapper
{
    public static IReadOnlyList<ArticleListItem> Map(
        IReadOnlyList<Article> articles,
        IReadOnlyDictionary<Guid, User> users,
        IReadOnlyDictionary<Guid, IReadOnlyList<Tag>> tagsByArticle)
    {
        return articles
            .Select(article =>
            {
                var author = users.TryGetValue(article.UserId, out var user)
                    ? user.Name
                    : "deleted user";

                var tags = tagsByArticle.TryGetValue(article.Id, out var articleTags)
                    ? articleTags
                    : Array.Empty<Tag>();

                return article.ToListItem(author, tags);
            })
            .ToArray();
    }
}
