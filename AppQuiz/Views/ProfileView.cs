
using System;

public class ProfileView
{
    public void ShowProfileMenu()
    {
        Console.WriteLine("\n--- MY PROFILE ---");
        Console.WriteLine("1. View profile");
        Console.WriteLine("2. Edit profile");
        Console.WriteLine("3. Return");
        Console.Write("Choose an option: ");
    }

    public void ShowProfile(User user)
    {
        Console.WriteLine("\n--- PROFILE INFORMATION ---");
        Console.WriteLine($"Name: {user.Name}");
        Console.WriteLine($"Username: {user.Username}");
        Console.WriteLine($"Age: {user.Age}");
        Console.WriteLine($"Email: {user.Email}");
        Console.WriteLine($"Role: {user.Role}");
    }

    public void ShowEditProfileMenu()
    {
        Console.WriteLine("\n--- EDIT PROFILE ---");
        Console.WriteLine("Leave a field blank to keep its current value.");
    }

    public string ReadName(string currentName)
    {
        Console.Write($"Name ({currentName}): ");
        return Console.ReadLine() ?? "";
    }

    public string ReadUsername(string currentUsername)
    {
        Console.Write($"Username ({currentUsername}): ");
        return Console.ReadLine() ?? "";
    }

    public string ReadAge(int currentAge)
    {
        Console.Write($"Age ({currentAge}): ");
        return Console.ReadLine() ?? "";
    }

    public string ReadEmail(string currentEmail)
    {
        Console.Write($"Email ({currentEmail}): ");
        return Console.ReadLine() ?? "";
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}
