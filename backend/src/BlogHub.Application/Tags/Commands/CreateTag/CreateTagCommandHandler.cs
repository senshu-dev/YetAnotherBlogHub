using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using BlogHub.Domain.Entities;
using MediatR;

namespace BlogHub.Application.Tags.Commands.CreateTag;

internal sealed class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, Guid>
{
    private readonly ITagRepository _repository;

    public CreateTagCommandHandler(ITagRepository repository) => _repository = repository;

    public async Task<Guid> Handle(
        CreateTagCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await _repository.ExistsAsync(request.UserId, name, cancellationToken))
            throw new ConflictException($"Tag '{name}' already exists.");

        var tag = Tag.Create(request.UserId, name);

        await _repository.AddAsync(tag, cancellationToken);

        return tag.Id;
    }
}
