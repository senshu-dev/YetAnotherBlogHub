using MediatR;

namespace BlogHub.Application.Articles.Commands.CreateArticle;

public sealed record CreateArticleCommand(
    Guid UserId,
    string Title,
    string? Details) : IRequest<Guid>;
