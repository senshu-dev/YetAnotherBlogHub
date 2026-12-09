using FluentValidation;

namespace BlogHub.Application.Tags.Commands.LinkTag;

internal sealed class LinkTagCommandValidator : AbstractValidator<LinkTagCommand>
{
    public LinkTagCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.ArticleId).NotEmpty();
        RuleFor(command => command.TagId).NotEmpty();
    }
}
