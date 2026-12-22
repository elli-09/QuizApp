
using System;
using System.Collections.Generic;
using System.Linq;

public class FlashcardService
{
    private readonly AppData data;
    private readonly JsonDataStore store;

    public FlashcardService(AppData data, JsonDataStore store)
    {
        this.data = data;
        this.store = store;
    }

    // Create a new flashcard deck
    public FlashcardDeck? CreateDeck(
        string title,
        string creatorUsername,
        Visibility visibility)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return null;
        }

        FlashcardDeck deck = new FlashcardDeck();

        deck.Id = data.FlashcardDecks.Count == 0
            ? 1
            : data.FlashcardDecks.Max(d => d.Id) + 1;

        deck.Title = title.Trim();
        deck.CreatorUsername = creatorUsername;
        deck.Visibility = visibility;

        data.FlashcardDecks.Add(deck);

        store.Save(data);

        return deck;
    }

    // Add a flashcard to a deck
    public bool AddFlashcard(
        int deckId,
        string username,
        string front,
        string back)
    {
        FlashcardDeck? deck = data.FlashcardDecks
            .FirstOrDefault(d => d.Id == deckId);

        if (deck == null ||
            deck.CreatorUsername != username)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(front) ||
            string.IsNullOrWhiteSpace(back))
        {
            return false;
        }

        Flashcard flashcard = new Flashcard();

        flashcard.Id = deck.Flashcards.Count == 0
            ? 1
            : deck.Flashcards.Max(f => f.Id) + 1;

        flashcard.Front = front.Trim();
        flashcard.Back = back.Trim();

        deck.Flashcards.Add(flashcard);

        store.Save(data);

        return true;
    }

    // Get all decks created by a user
    public List<FlashcardDeck> GetUserDecks(string username)
    {
        return data.FlashcardDecks
            .Where(d => d.CreatorUsername == username)
            .ToList();
    }

    // Get all public decks
    public List<FlashcardDeck> GetPublicDecks()
    {
        return data.FlashcardDecks
            .Where(d => d.Visibility == Visibility.Public)
            .ToList();
    }

    // Edit a flashcard
    public bool EditFlashcard(
        int deckId,
        int flashcardId,
        string username,
        string front,
        string back)
    {
        FlashcardDeck? deck = data.FlashcardDecks
            .FirstOrDefault(d => d.Id == deckId);

        if (deck == null ||
            deck.CreatorUsername != username)
        {
            return false;
        }

        Flashcard? flashcard = deck.Flashcards
            .FirstOrDefault(f => f.Id == flashcardId);

        if (flashcard == null ||
            string.IsNullOrWhiteSpace(front) ||
            string.IsNullOrWhiteSpace(back))
        {
            return false;
        }

        flashcard.Front = front.Trim();
        flashcard.Back = back.Trim();

        store.Save(data);

        return true;
    }

    // Delete a flashcard
    public bool DeleteFlashcard(
        int deckId,
        int flashcardId,
        string username)
    {
        FlashcardDeck? deck = data.FlashcardDecks
            .FirstOrDefault(d => d.Id == deckId);

        if (deck == null ||
            deck.CreatorUsername != username)
        {
            return false;
        }

        Flashcard? flashcard = deck.Flashcards
            .FirstOrDefault(f => f.Id == flashcardId);

        if (flashcard == null)
        {
            return false;
        }

        deck.Flashcards.Remove(flashcard);

        store.Save(data);

        return true;
    }

    // Delete an entire deck
    public bool DeleteDeck(int deckId, string username)
    {
        FlashcardDeck? deck = data.FlashcardDecks
            .FirstOrDefault(d => d.Id == deckId);

        if (deck == null ||
            deck.CreatorUsername != username)
        {
            return false;
        }

        data.FlashcardDecks.Remove(deck);

        store.Save(data);

        return true;
    }

    // Generate flashcards from a public quiz
    public FlashcardDeck? GenerateFromQuiz(
        int quizId,
        string username,
        string deckTitle)
    {
        Quiz? quiz = data.Quizzes
            .FirstOrDefault(q => q.Id == quizId);

        if (quiz == null ||
            quiz.Visibility != Visibility.Public ||
            quiz.Status != QuizStatus.Published ||
            quiz.Questions.Count == 0)
        {
            return null;
        }

        FlashcardDeck deck = new FlashcardDeck();

        deck.Id = data.FlashcardDecks.Count == 0
            ? 1
            : data.FlashcardDecks.Max(d => d.Id) + 1;

        deck.Title = deckTitle;
        deck.CreatorUsername = username;
        deck.Visibility = Visibility.Private;

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            Question question = quiz.Questions[i];

            List<AnswerOption> correctAnswers =
                question.AnswerOptions
                    .Where(a => a.IsCorrect)
                    .ToList();

            if (correctAnswers.Count != 1)
            {
                return null;
            }

            Flashcard flashcard = new Flashcard();

            flashcard.Id = i + 1;
            flashcard.Front = question.Text;
            flashcard.Back = correctAnswers[0].Text;

            deck.Flashcards.Add(flashcard);
        }

        data.FlashcardDecks.Add(deck);

        store.Save(data);

        return deck;
    }
}
