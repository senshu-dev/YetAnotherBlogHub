using FluentValidation;

namespace BlogHub.Application.Articles.Queries.GetArticle;

internal sealed class GetArticleQueryValidator : AbstractValidator<GetArticleQuery>
{
    public GetArticleQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
    }
}
