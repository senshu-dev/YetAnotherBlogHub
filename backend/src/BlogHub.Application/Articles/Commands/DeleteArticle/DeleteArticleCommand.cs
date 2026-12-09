using MediatR;

namespace BlogHub.Application.Articles.Commands.DeleteArticle;

public sealed record DeleteArticleCommand(Guid Id, Guid UserId) : IRequest<Guid>;
