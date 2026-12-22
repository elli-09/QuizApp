
using System;
using System.Linq;

public class UserService
{
    private readonly AppData data;
    private readonly JsonDataStore store;

    public UserService(AppData data, JsonDataStore store)
    {
        this.data = data;
        this.store = store;
    }

    // Checks whether a username already exists
    public bool UsernameExists(string username)
    {
        return data.Users.Any(user =>
            string.Equals(
                user.Username,
                username,
                StringComparison.OrdinalIgnoreCase));
    }

    // Finds a user by username
    public User? FindUser(string username)
    {
        return data.Users.FirstOrDefault(user =>
            string.Equals(
                user.Username,
                username,
                StringComparison.OrdinalIgnoreCase));
    }

    // Registers a new user
    public bool RegisterUser(
        string name,
        string username,
        int age,
        string email,
        UserRole role)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (age <= 0)
        {
            return false;
        }

        if (role != UserRole.Student &&
            role != UserRole.Teacher)
        {
            return false;
        }

        if (UsernameExists(username))
        {
            return false;
        }

        int newId = 1;

        if (data.Users.Count > 0)
        {
            newId = data.Users.Max(user => user.Id) + 1;
        }

        User newUser = new User
        {
            Id = newId,
            Name = name.Trim(),
            Username = username.Trim(),
            Age = age,
            Email = email.Trim(),
            Role = role
        };

        data.Users.Add(newUser);

        store.Save(data);

        return true;
    }

    // Updates an existing user's profile
    public bool UpdateUser(
        User user,
        string name,
        string username,
        int age,
        string email)
    {
        if (!data.Users.Contains(user))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        if (age <= 0)
        {
            return false;
        }

        User? existingUser = FindUser(username);

        if (existingUser != null && existingUser != user)
        {
            return false;
        }

        user.Name = name.Trim();
        user.Username = username.Trim();
        user.Age = age;
        user.Email = email.Trim();

        store.Save(data);

        return true;
    }

    // Returns all registered users
    public List<User> GetAllUsers()
    {
        return data.Users;
    }
}
