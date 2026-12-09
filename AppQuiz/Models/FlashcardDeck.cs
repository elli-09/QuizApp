using System.Collections.Generic;
public enum Visibility
{
    Private,
    Public
}
public class FlashcardDeck
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string CreatorUsername { get; set; }

    public Visibility Visibility { get; set; }

    public List<Flashcard> Flashcards { get; set; }

    public FlashcardDeck()
    {
        Title = "";
        Description = "";
        CreatorUsername = "";

        Visibility = Visibility.Private;

        Flashcards = new List<Flashcard>();
    }
}