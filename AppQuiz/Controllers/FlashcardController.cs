
public class FlashcardController
{
    private readonly FlashcardService flashcardService;
    private readonly FlashcardView flashcardView;

    public FlashcardController(
        FlashcardService flashcardService,
        FlashcardView flashcardView)
    {
        this.flashcardService = flashcardService;
        this.flashcardView = flashcardView;
    }

    public void FlashcardMenu(string currentUsername)
    {
        while (true)
        {
            flashcardView.ShowFlashcardMenu();

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    CreateDeck(currentUsername);
                    break;

                case 2:
                    ViewMyDecks(currentUsername);
                    break;

                case 3:
                    AddFlashcard(currentUsername);
                    break;

                case 4:
                    DeleteDeck(currentUsername);
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private void CreateDeck(string currentUsername)
    {
        string title = flashcardView.ReadDeckTitle();

        Visibility visibility = flashcardView.ReadVisibility();

        bool success = flashcardService.CreateDeck(
            title,
            currentUsername,
            visibility);

        if (success)
        {
            Console.WriteLine("Flashcard deck created successfully.");
        }
        else
        {
            Console.WriteLine("Could not create flashcard deck.");
        }
    }

    private void ViewMyDecks(string currentUsername)
    {
        List<FlashcardDeck> decks =
            flashcardService.GetUserDecks(currentUsername);

        flashcardView.ShowDecks(decks);
    }

    private void AddFlashcard(string currentUsername)
    {
        List<FlashcardDeck> decks =
            flashcardService.GetUserDecks(currentUsername);

        if (decks.Count == 0)
        {
            Console.WriteLine("You do not have any flashcard decks.");
            return;
        }

        flashcardView.ShowDecks(decks);

        Console.Write("Enter deck ID: ");

        if (!int.TryParse(Console.ReadLine(), out int deckId))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        string front = flashcardView.ReadFront();
        string back = flashcardView.ReadBack();

        bool success = flashcardService.AddFlashcard(
            deckId,
            currentUsername,
            front,
            back);

        if (success)
        {
            Console.WriteLine("Flashcard added successfully.");
        }
        else
        {
            Console.WriteLine("Could not add flashcard.");
        }
    }

    private void DeleteDeck(string currentUsername)
    {
        List<FlashcardDeck> decks =
            flashcardService.GetUserDecks(currentUsername);

        if (decks.Count == 0)
        {
            Console.WriteLine("You do not have any decks to delete.");
            return;
        }

        flashcardView.ShowDecks(decks);

        Console.Write("Enter deck ID to delete: ");

        if (!int.TryParse(Console.ReadLine(), out int deckId))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        bool success = flashcardService.DeleteDeck(
            deckId,
            currentUsername);

        if (success)
        {
            Console.WriteLine("Deck deleted successfully.");
        }
        else
        {
            Console.WriteLine("Deck not found or access denied.");
        }
    }
}
