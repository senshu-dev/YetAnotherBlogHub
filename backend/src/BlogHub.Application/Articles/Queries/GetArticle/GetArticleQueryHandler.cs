using BlogHub.Application.Articles.Models;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Mapping;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Articles.Queries.GetArticle;

internal sealed class GetArticleQueryHandler
    : IRequestHandler<GetArticleQuery, ArticleDetails>
{
    private readonly IArticleRepository _articleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITagRepository _tagRepository;
    private readonly ICommentRepository _commentRepository;

    public GetArticleQueryHandler(
        IArticleRepository articleRepository,
        IUserRepository userRepository,
        ITagRepository tagRepository,
        ICommentRepository commentRepository)
    {
        _articleRepository = articleRepository;
        _userRepository = userRepository;
        _tagRepository = tagRepository;
        _commentRepository = commentRepository;
    }

    public async Task<ArticleDetails> Handle(
        GetArticleQuery request,
        CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetAsync(request.Id, cancellationToken);

        if (article is null)
            throw NotFoundException.For("Article", request.Id);

        var tags = await _tagRepository.ListByArticleIdAsync(article.Id, cancellationToken);
        var comments = await _commentRepository.ListByArticleIdAsync(article.Id, cancellationToken);

        var userIds = comments
            .Select(comment => comment.UserId)
            .Append(article.UserId)
            .Distinct()
            .ToArray();

        var users = await _userRepository.GetByIdsAsync(userIds, cancellationToken);

        var author = users.TryGetValue(article.UserId, out var user)
            ? user.Name
            : "deleted user";

        return article.ToDetails(author, tags, comments, users);
    }
}
