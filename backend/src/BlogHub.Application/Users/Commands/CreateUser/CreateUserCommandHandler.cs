using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Users.Commands.CreateUser;

internal sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _repository;

    public CreateUserCommandHandler(IUserRepository repository) => _repository = repository;

    public async Task<Guid> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _repository.GetAsync(request.Id, cancellationToken);

        if (existing is not null)
        {
            existing.Rename(request.Name);
            await _repository.UpdateAsync(existing, cancellationToken);
            return existing.Id;
        }

        var user = User.Create(request.Id, request.Name);

        await _repository.AddAsync(user, cancellationToken);

        return user.Id;
    }
}
