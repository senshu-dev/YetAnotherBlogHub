using FluentValidation;

namespace BlogHub.Application.Articles.Commands.DeleteArticle;

internal sealed class DeleteArticleCommandValidator
    : AbstractValidator<DeleteArticleCommand>
{
    public DeleteArticleCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.UserId).NotEmpty();
    }
}
