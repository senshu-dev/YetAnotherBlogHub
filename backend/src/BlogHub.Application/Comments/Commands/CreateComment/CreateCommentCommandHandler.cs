using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Comments.Commands.CreateComment;

internal sealed class CreateCommentCommandHandler
    : IRequestHandler<CreateCommentCommand, Guid>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IArticleRepository _articleRepository;
    private readonly TimeProvider _timeProvider;

    public CreateCommentCommandHandler(
        ICommentRepository commentRepository,
        IArticleRepository articleRepository,
        TimeProvider timeProvider)
    {
        _commentRepository = commentRepository;
        _articleRepository = articleRepository;
        _timeProvider = timeProvider;
    }

    public async Task<Guid> Handle(
        CreateCommentCommand request,
        CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetAsync(request.ArticleId, cancellationToken);

        if (article is null)
            throw NotFoundException.For("Article", request.ArticleId);

        var comment = Comment.Create(
            request.UserId,
            article.Id,
            request.Content.Trim(),
            _timeProvider.GetUtcNow());

        await _commentRepository.AddAsync(comment, cancellationToken);

        return comment.Id;
    }
}
