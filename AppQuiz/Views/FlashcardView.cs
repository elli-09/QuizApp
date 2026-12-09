using System;
using System.Collections.Generic;

public class FlashcardView
{
    // Main Flashcard Menu
    public void ShowFlashcardMenu()
    {
        Console.WriteLine("\n===== FLASHCARDS =====");
        Console.WriteLine("1. Create new deck");
        Console.WriteLine("2. View my decks");
        Console.WriteLine("3. Add flashcard");
        Console.WriteLine("4. View flashcards");
        Console.WriteLine("5. Generate flashcards from quiz");
        Console.WriteLine("6. Delete deck");
        Console.WriteLine("7. Return");
        Console.Write("Choose an option: ");
    }

    // Read menu choice
    public int ReadChoice()
    {
        if (int.TryParse(Console.ReadLine(), out int choice))
        {
            return choice;
        }

        return -1;
    }

    // Read deck information
    public string ReadDeckTitle()
    {
        return ReadRequiredText("Enter deck title: ");
    }

    public Visibility ReadVisibility()
    {
        while (true)
        {
            Console.WriteLine("\nChoose deck visibility:");
            Console.WriteLine("1. Public");
            Console.WriteLine("2. Private");
            Console.Write("Your choice: ");

            int choice = ReadChoice();

            switch (choice)
            {
                case 1:
                    return Visibility.Public;

                case 2:
                    return Visibility.Private;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    // Read flashcard information
    public Flashcard ReadFlashcard()
    {
        Console.WriteLine("\n===== NEW FLASHCARD =====");

        string front = ReadRequiredText("Enter question: ");
        string back = ReadRequiredText("Enter answer: ");

        Flashcard flashcard = new Flashcard();

        flashcard.Front = front;
        flashcard.Back = back;

        return flashcard;
    }

    // Display all decks
    public void ShowDecks(List<FlashcardDeck> decks)
    {
        if (decks.Count == 0)
        {
            Console.WriteLine("No flashcard decks found.");
            return;
        }

        Console.WriteLine("\n===== MY FLASHCARD DECKS =====");

        for (int i = 0; i < decks.Count; i++)
        {
            Console.WriteLine(
                $"{decks[i].Id}. {decks[i].Title}");

            Console.WriteLine(
                $"Cards: {decks[i].Flashcards.Count}");

            Console.WriteLine(
                $"Visibility: {decks[i].Visibility}");

            Console.WriteLine();
        }
    }

    // Display one deck
    public void ShowDeckDetails(FlashcardDeck deck)
    {
        Console.WriteLine("\n===== " + deck.Title + " =====");

        if (deck.Flashcards.Count == 0)
        {
            Console.WriteLine("This deck has no flashcards.");
            return;
        }

        for (int i = 0; i < deck.Flashcards.Count; i++)
        {
            Console.WriteLine($"\nCard {i + 1}");
            Console.WriteLine("Question: " +
                deck.Flashcards[i].Front);

            Console.WriteLine("Answer: " +
                deck.Flashcards[i].Back);
        }
    }

    // Select a deck
    public int ReadDeckId()
    {
        Console.Write("Enter deck ID: ");
        return ReadChoice();
    }

    // Display messages
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    // Read required text
    private string ReadRequiredText(string prompt)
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
}