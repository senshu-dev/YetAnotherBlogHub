using FluentValidation;

namespace BlogHub.Application.Articles.Commands.CreateArticle;

internal sealed class CreateArticleCommandValidator
    : AbstractValidator<CreateArticleCommand>
{
    public CreateArticleCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();

        RuleFor(command => command.Title)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(100);

        RuleFor(command => command.Details)
            .MaximumLength(5000);
    }
}
