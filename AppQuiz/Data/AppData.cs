
using System.Collections.Generic;
using AppQuiz.Models;

public class AppData
{
    public List<User> Users { get; set; }
    public List<Quiz> Quizzes { get; set; }
    public List<QuizAttempt> QuizAttempts { get; set; }
    public List<FlashcardDeck> FlashcardDecks { get; set; }

    public AppData()
    {
        Users = new List<User>();
        Quizzes = new List<Quiz>();
        QuizAttempts = new List<QuizAttempt>();
        FlashcardDecks = new List<FlashcardDeck>();
    }
}
