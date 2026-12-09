
using System;

public class MainView
{
    // Displays the welcome screen
    public void ShowWelcome()
    {
        Console.Clear();

        Console.WriteLine("================================");
        Console.WriteLine("            QUIZORA             ");
        Console.WriteLine("       LEARN. TEST. REMEMBER.   ");
        Console.WriteLine("================================");
        Console.WriteLine();
    }

    // Displays the main menu
    public void ShowMainMenu()
    {
        Console.WriteLine("MAIN MENU");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Exit");
        Console.WriteLine();
        Console.Write("Choose an option: ");
    }

    // Reads the user's menu choice
    public int ReadChoice()
    {
        if (int.TryParse(Console.ReadLine(), out int choice))
        {
            return choice;
        }

        return -1;
    }

    // Displays a message
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    // Reads required text from the user
    public string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string value = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("This field is required.");
        }
    }

    // Pauses the program until the user presses Enter
    public void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}
