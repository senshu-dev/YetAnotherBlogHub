using FluentValidation;

namespace BlogHub.Application.Comments.Commands.DeleteComment;

internal sealed class DeleteCommentCommandValidator
    : AbstractValidator<DeleteCommentCommand>
{
    public DeleteCommentCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.ArticleId).NotEmpty();
        RuleFor(command => command.UserId).NotEmpty();
    }
}
