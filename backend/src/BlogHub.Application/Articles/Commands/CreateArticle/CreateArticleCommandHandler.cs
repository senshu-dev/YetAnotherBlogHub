using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Articles.Commands.CreateArticle;

internal sealed class CreateArticleCommandHandler
    : IRequestHandler<CreateArticleCommand, Guid>
{
    private readonly IArticleRepository _repository;
    private readonly TimeProvider _timeProvider;

    public CreateArticleCommandHandler(
        IArticleRepository repository,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<Guid> Handle(
        CreateArticleCommand request,
        CancellationToken cancellationToken)
    {
        var article = Article.Create(
            request.UserId,
            request.Title.Trim(),
            request.Details?.Trim(),
            _timeProvider.GetUtcNow());

        await _repository.AddAsync(article, cancellationToken);

        return article.Id;
    }
}
