using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using MediatR;

namespace BlogHub.Application.Articles.Commands.DeleteArticle;

internal sealed class DeleteArticleCommandHandler
    : IRequestHandler<DeleteArticleCommand, Guid>
{
    private readonly IArticleRepository _repository;

    public DeleteArticleCommandHandler(IArticleRepository repository) =>
        _repository = repository;

    public async Task<Guid> Handle(
        DeleteArticleCommand request,
        CancellationToken cancellationToken)
    {
        var article = await _repository.GetAsync(request.Id, cancellationToken);

        if (article is null || article.UserId != request.UserId)
            throw NotFoundException.For("Article", request.Id);

        await _repository.DeleteAsync(article, cancellationToken);

        return article.Id;
    }
}
