namespace BlogHub.Api.Contracts;

public sealed record CreateArticleRequest(string Title, string? Details);

public sealed record UpdateArticleRequest(string Title, string? Details);

public sealed record CreateCommentRequest(string Content);

public sealed record CreateTagRequest(string Name);

public sealed record LinkTagRequest(Guid TagId);
