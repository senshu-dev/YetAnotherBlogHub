using FluentValidation;

namespace BlogHub.Application.Tags.Commands.UnlinkTag;

internal sealed class UnlinkTagCommandValidator : AbstractValidator<UnlinkTagCommand>
{
    public UnlinkTagCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.ArticleId).NotEmpty();
        RuleFor(command => command.TagId).NotEmpty();
    }
}
