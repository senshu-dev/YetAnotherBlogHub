using FluentValidation;

namespace BlogHub.Application.Tags.Queries.GetUserTags;

internal sealed class GetUserTagsQueryValidator : AbstractValidator<GetUserTagsQuery>
{
    public GetUserTagsQueryValidator()
    {
        RuleFor(query => query.UserId).NotEmpty();
    }
}
