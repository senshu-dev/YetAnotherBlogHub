using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using MediatR;

namespace BlogHub.Application.Comments.Commands.DeleteComment;

internal sealed class DeleteCommentCommandHandler
    : IRequestHandler<DeleteCommentCommand, Guid>
{
    private readonly ICommentRepository _repository;

    public DeleteCommentCommandHandler(ICommentRepository repository) =>
        _repository = repository;

    public async Task<Guid> Handle(
        DeleteCommentCommand request,
        CancellationToken cancellationToken)
    {
        var comment = await _repository.GetAsync(request.Id, cancellationToken);

        if (comment is null ||
            comment.UserId != request.UserId ||
            comment.ArticleId != request.ArticleId)
        {
            throw NotFoundException.For("Comment", request.Id);
        }

        await _repository.DeleteAsync(comment, cancellationToken);

        return comment.Id;
    }
}
