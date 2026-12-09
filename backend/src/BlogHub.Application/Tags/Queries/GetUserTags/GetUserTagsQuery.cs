using BlogHub.Application.Tags.Models;
using MediatR;

namespace BlogHub.Application.Tags.Queries.GetUserTags;

public sealed record GetUserTagsQuery(Guid UserId) : IRequest<IReadOnlyList<TagDto>>;
