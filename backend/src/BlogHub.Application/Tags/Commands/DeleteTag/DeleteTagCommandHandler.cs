using BlogHub.Application.Common.Exceptions;
using BlogHub.Application.Common.Interfaces;
using MediatR;

namespace BlogHub.Application.Tags.Commands.DeleteTag;

internal sealed class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, Guid>
{
    private readonly ITagRepository _repository;

    public DeleteTagCommandHandler(ITagRepository repository) => _repository = repository;

    public async Task<Guid> Handle(
        DeleteTagCommand request,
        CancellationToken cancellationToken)
    {
        var tag = await _repository.GetAsync(request.Id, cancellationToken);

        if (tag is null || tag.UserId != request.UserId)
            throw NotFoundException.For("Tag", request.Id);

        await _repository.DeleteAsync(tag, cancellationToken);

        return tag.Id;
    }
}
