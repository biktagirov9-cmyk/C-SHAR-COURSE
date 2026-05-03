namespace HW3.Task1;

public class User : IEntity
{
    public int Id { get; }
    public string Username { get; }
    public string Email { get; }

    public User(int id, string username, string email)
    {
        Id = id;
        Username = username;
        Email = email;
    }

    public override string ToString() => $"User #{Id}: {Username} ({Email})";
}
