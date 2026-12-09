using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Tags.Commands.LinkTag;

internal sealed class LinkTagCommandHandler : IRequestHandler<LinkTagCommand, Guid>
{
    private readonly IArticleRepository _articleRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IArticleTagRepository _linkRepository;

    public LinkTagCommandHandler(
        IArticleRepository articleRepository,
        ITagRepository tagRepository,
        IArticleTagRepository linkRepository)
    {
        _articleRepository = articleRepository;
        _tagRepository = tagRepository;
        _linkRepository = linkRepository;
    }

    public async Task<Guid> Handle(
        LinkTagCommand request,
        CancellationToken cancellationToken)
    {
        var tag = await _tagRepository.GetAsync(request.TagId, cancellationToken);

        if (tag is null || tag.UserId != request.UserId)
            throw NotFoundException.For("Tag", request.TagId);

        var article = await _articleRepository.GetAsync(request.ArticleId, cancellationToken);

        if (article is null || article.UserId != request.UserId)
            throw NotFoundException.For("Article", request.ArticleId);

        var link = await _linkRepository.GetAsync(article.Id, tag.Id, cancellationToken);

        if (link is not null)
            return link.Id;

        link = ArticleTag.Create(article.Id, tag.Id);

        await _linkRepository.AddAsync(link, cancellationToken);

        return link.Id;
    }
}
