using BlogHub.Application.Comments.Models;
using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Mapping;
using MediatR;

namespace BlogHub.Application.Comments.Queries.GetArticleComments;

internal sealed class GetArticleCommentsQueryHandler
    : IRequestHandler<GetArticleCommentsQuery, IReadOnlyList<CommentDto>>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly IUserRepository _userRepository;

    public GetArticleCommentsQueryHandler(
        ICommentRepository commentRepository,
        IArticleRepository articleRepository,
        IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _articleRepository = articleRepository;
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(
        GetArticleCommentsQuery request,
        CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetAsync(request.ArticleId, cancellationToken);

        if (article is null)
            throw NotFoundException.For("Article", request.ArticleId);

        var comments = await _commentRepository.ListByArticleIdAsync(
            request.ArticleId,
            cancellationToken);

        if (comments.Count == 0)
            return Array.Empty<CommentDto>();

        var userIds = comments
            .Select(comment => comment.UserId)
            .Distinct()
            .ToArray();

        var users = await _userRepository.GetByIdsAsync(userIds, cancellationToken);

        return comments
            .Select(comment => comment.ToDto(
                users.TryGetValue(comment.UserId, out var user) ? user.Name : "deleted user"))
            .ToArray();
    }
}
