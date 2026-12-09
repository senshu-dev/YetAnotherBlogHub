using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Mapping;
using BlogHub.Application.Tags.Models;
using MediatR;

namespace BlogHub.Application.Tags.Queries.GetTags;

internal sealed class GetTagsQueryHandler : IRequestHandler<GetTagsQuery, IReadOnlyList<TagDto>>
{
    private readonly ITagRepository _repository;

    public GetTagsQueryHandler(ITagRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<TagDto>> Handle(
        GetTagsQuery request,
        CancellationToken cancellationToken)
    {
        var tags = await _repository.ListAsync(null, cancellationToken);

        return tags.Select(tag => tag.ToDto()).ToArray();
    }
}
