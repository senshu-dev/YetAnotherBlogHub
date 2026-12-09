namespace BlogHub.Domain.Entities;

public sealed class User
{
    private User() { }

    private User(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public static User Create(Guid id, string name) => new(id, name);

    public void Rename(string name) => Name = name;
}
