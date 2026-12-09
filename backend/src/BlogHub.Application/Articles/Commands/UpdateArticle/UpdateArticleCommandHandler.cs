using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using MediatR;

namespace BlogHub.Application.Articles.Commands.UpdateArticle;

internal sealed class UpdateArticleCommandHandler
    : IRequestHandler<UpdateArticleCommand, Guid>
{
    private readonly IArticleRepository _repository;
    private readonly TimeProvider _timeProvider;

    public UpdateArticleCommandHandler(
        IArticleRepository repository,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<Guid> Handle(
        UpdateArticleCommand request,
        CancellationToken cancellationToken)
    {
        var article = await _repository.GetAsync(request.Id, cancellationToken);

        if (article is null || article.UserId != request.UserId)
            throw NotFoundException.For("Article", request.Id);

        article.Update(
            request.Title.Trim(),
            request.Details?.Trim(),
            _timeProvider.GetUtcNow());

        await _repository.UpdateAsync(article, cancellationToken);

        return article.Id;
    }
}
