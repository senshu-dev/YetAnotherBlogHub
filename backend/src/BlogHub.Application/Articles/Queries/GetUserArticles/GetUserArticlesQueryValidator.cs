using FluentValidation;

namespace BlogHub.Application.Articles.Queries.GetUserArticles;

internal sealed class GetUserArticlesQueryValidator : AbstractValidator<GetUserArticlesQuery>
{
    private static readonly string[] SortProperties = ["createdAt", "updatedAt", "title"];
    private static readonly string[] SortDirections = ["asc", "desc"];

    public GetUserArticlesQueryValidator()
    {
        RuleFor(query => query.UserId).NotEmpty();
        RuleFor(query => query.Page).GreaterThanOrEqualTo(0);
        RuleFor(query => query.Size).InclusiveBetween(1, 50);
        RuleFor(query => query.Search).MaximumLength(100);

        RuleFor(query => query.SortBy)
            .Must(value => string.IsNullOrWhiteSpace(value) || SortProperties.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be one of: createdAt, updatedAt, title.");

        RuleFor(query => query.SortDirection)
            .Must(value => string.IsNullOrWhiteSpace(value) || SortDirections.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be 'asc' or 'desc'.");
    }
}
