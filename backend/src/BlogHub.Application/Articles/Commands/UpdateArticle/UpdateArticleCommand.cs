using MediatR;

namespace BlogHub.Application.Articles.Commands.UpdateArticle;

public sealed record UpdateArticleCommand(
    Guid Id,
    Guid UserId,
    string Title,
    string? Details) : IRequest<Guid>;
