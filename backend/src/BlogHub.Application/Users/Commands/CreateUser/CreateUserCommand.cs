using MediatR;

namespace BlogHub.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(Guid Id, string Name) : IRequest<Guid>;
