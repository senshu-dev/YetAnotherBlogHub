using BlogHub.Application.Articles.Models;
using MediatR;

namespace BlogHub.Application.Articles.Queries.GetArticle;

public sealed record GetArticleQuery(Guid Id) : IRequest<ArticleDetails>;
