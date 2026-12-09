namespace BlogHub.Application.Common.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public static NotFoundException For(string entity, object id) =>
        new($"{entity} with id '{id}' was not found.");
}
