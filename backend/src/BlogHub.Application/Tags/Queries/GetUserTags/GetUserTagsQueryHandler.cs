using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Common.Mapping;
using BlogHub.Application.Tags.Models;
using MediatR;

namespace BlogHub.Application.Tags.Queries.GetUserTags;

internal sealed class GetUserTagsQueryHandler
    : IRequestHandler<GetUserTagsQuery, IReadOnlyList<TagDto>>
{
    private readonly ITagRepository _repository;

    public GetUserTagsQueryHandler(ITagRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<TagDto>> Handle(
        GetUserTagsQuery request,
        CancellationToken cancellationToken)
    {
        var tags = await _repository.ListAsync(request.UserId, cancellationToken);

        return tags.Select(tag => tag.ToDto()).ToArray();
    }
}
