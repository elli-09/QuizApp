
using System;

public class MainController
{
    private readonly UserService userService;
    private readonly QuizService quizService;
    private readonly FlashcardService flashcardService;
    private readonly JsonDataStore store;

    public MainController(
        UserService userService,
        QuizService quizService,
        FlashcardService flashcardService,
        JsonDataStore store)
    {
        this.userService = userService;
        this.quizService = quizService;
        this.flashcardService = flashcardService;
        this.store = store;
    }

    public void Start()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("======================");
            Console.WriteLine("       QUIZORA");
            Console.WriteLine("======================");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.WriteLine("======================");
            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Enter a valid number.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Registration will be implemented soon.");
                    Console.ReadKey();
                    break;

                case 2:
                    Login();
                    break;

                case 3:
                    Console.WriteLine("Thank you for using Quizora!");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void Login()
    {
        Console.Clear();

        Console.WriteLine("LOGIN");
        Console.WriteLine("----------------------");

        Console.Write("Enter username: ");
        string username = Console.ReadLine() ?? "";

        User? currentUser = userService.FindUser(username);

        if (currentUser == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Welcome, {currentUser.Name}!");
        Console.WriteLine($"Role: {currentUser.Role}");

        Console.ReadKey();

        // The user will be redirected to the appropriate menu here.
    }
}
