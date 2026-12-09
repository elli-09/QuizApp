using System;

public class AdminView
{
    // Main Admin Menu
    public void ShowAdminMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========== ADMIN MENU ==========");
        Console.WriteLine("1. View Users");
        Console.WriteLine("2. Add User");
        Console.WriteLine("3. Remove User");
        Console.WriteLine("4. Manage Quizzes");
        Console.WriteLine("5. View Statistics");
        Console.WriteLine("6. Logout");
        Console.WriteLine("================================");
        Console.Write("Choose an option: ");
    }

    // Display all registered users
    public void ShowUsers(List<User> users)
    {
        Console.WriteLine();
        Console.WriteLine("========== REGISTERED USERS ==========");

        if (users.Count == 0)
        {
            Console.WriteLine("No users found.");
            return;
        }

        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {users[i].Name} ({users[i].Username}) - {users[i].Role}");
        }
    }

    // Read information for a new user
    public User ReadNewUser()
    {
        Console.Write("Enter name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter username: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("Enter age: ");
        int.TryParse(Console.ReadLine(), out int age);

        Console.Write("Enter email: ");
        string email = Console.ReadLine() ?? "";

        return new User(name, username, age, email, default(UserRole));
    }

    // Read username for user removal
    public string ReadUsernameToRemove()
    {
        Console.Write("Enter the username to remove: ");
        return Console.ReadLine() ?? "";
    }

    // Display messages
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    // Read menu choice
    public bool TryReadChoice(out int choice)
    {
        return int.TryParse(Console.ReadLine(), out choice);
    }
}