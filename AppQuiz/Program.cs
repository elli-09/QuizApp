using Quizora.Controllers;
using Quizora.Data;
using Quizora.Models;
using Quizora.Services;
using Quizora.Views;

internal class Program
{
    static void Main(string[] args)
    {
        // Load saved data
        JsonDataStore store = new JsonDataStore();
        AppData data = store.Load();

        // Create services
        UserService userService = new UserService(data, store);
        QuizService quizService = new QuizService(data, store);
        FlashcardService flashcardService =
            new FlashcardService(data, store);

        // Create views
        MainView mainView = new MainView();

        // Create main controller
        MainController mainController = new MainController(
            userService,
            quizService,
            flashcardService,
            mainView,
            store);

        // Start application
        mainController.Start();
    }
}