using FluentValidation;

namespace BlogHub.Application.Articles.Commands.UpdateArticle;

internal sealed class UpdateArticleCommandValidator
    : AbstractValidator<UpdateArticleCommand>
{
    public UpdateArticleCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.UserId).NotEmpty();

        RuleFor(command => command.Title)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(100);

        RuleFor(command => command.Details)
            .MaximumLength(5000);
    }
}
