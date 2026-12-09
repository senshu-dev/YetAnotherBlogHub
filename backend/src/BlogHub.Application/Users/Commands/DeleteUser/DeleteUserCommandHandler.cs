using BlogHub.Application.Common.Interfaces;
using MediatR;

namespace BlogHub.Application.Users.Commands.DeleteUser;

internal sealed class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Guid>
{
    private readonly IUserRepository _repository;

    public DeleteUserCommandHandler(IUserRepository repository) => _repository = repository;

    public async Task<Guid> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _repository.GetAsync(request.Id, cancellationToken);

        if (user is null)
            return request.Id;

        await _repository.DeleteAsync(user, cancellationToken);

        return user.Id;
    }
}
