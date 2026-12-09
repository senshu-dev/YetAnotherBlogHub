using MediatR;

namespace BlogHub.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(Guid Id) : IRequest<Guid>;
