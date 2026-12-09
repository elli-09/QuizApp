public class User
{
    public int Id { get; set; }

    public string Name { get; set; }
    public string Username { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }

    public UserRole Role { get; set; }

    public User()
    {
        Name = "";
        Username = "";
        Email = "";
    }

    public User(string name, string username, int age, string email, UserRole role)
    {
        Name = name;
        Username = username;
        Age = age;
        Email = email;
        Role = role;
    }
}
