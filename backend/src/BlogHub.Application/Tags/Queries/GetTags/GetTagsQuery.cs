using BlogHub.Application.Tags.Models;
using MediatR;

namespace BlogHub.Application.Tags.Queries.GetTags;

public sealed record GetTagsQuery : IRequest<IReadOnlyList<TagDto>>;
