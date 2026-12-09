using FluentValidation;

namespace BlogHub.Application.Comments.Queries.GetArticleComments;

internal sealed class GetArticleCommentsQueryValidator
    : AbstractValidator<GetArticleCommentsQuery>
{
    public GetArticleCommentsQueryValidator()
    {
        RuleFor(query => query.ArticleId).NotEmpty();
    }
}
