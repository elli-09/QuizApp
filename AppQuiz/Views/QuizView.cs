
using System;
using System.Collections.Generic;

public class QuizView
{
    // Displays the main quiz menu
    public void ShowQuizMenu()
    {
        Console.WriteLine("\n===== QUIZ MENU =====");
        Console.WriteLine("1. Create quiz");
        Console.WriteLine("2. View my quizzes");
        Console.WriteLine("3. View quiz details");
        Console.WriteLine("4. Edit quiz");
        Console.WriteLine("5. Delete quiz");
        Console.WriteLine("6. Explore public quizzes");
        Console.WriteLine("7. Take a quiz");
        Console.WriteLine("8. Return");
        Console.Write("Choose an option: ");
    }

    // Displays all available quizzes
    public void ShowQuizzes(List<Quiz> quizzes)
    {
        if (quizzes.Count == 0)
        {
            Console.WriteLine("No quizzes found.");
            return;
        }

        Console.WriteLine("\n===== AVAILABLE QUIZZES =====");

        for (int i = 0; i < quizzes.Count; i++)
        {
            Console.WriteLine(
                $"{quizzes[i].Id}. {quizzes[i].Title}");
        }
    }

    // Reads a quiz title
    public string ReadQuizTitle()
    {
        Console.Write("Enter quiz title: ");
        return Console.ReadLine() ?? "";
    }

    // Reads a quiz description
    public string ReadQuizDescription()
    {
        Console.Write("Enter quiz description: ");
        return Console.ReadLine() ?? "";
    }

    // Reads the number of questions
    public int ReadQuestionCount()
    {
        while (true)
        {
            Console.Write("Enter number of questions: ");

            if (int.TryParse(Console.ReadLine(), out int count)
                && count > 0)
            {
                return count;
            }

            Console.WriteLine("Enter a positive whole number.");
        }
    }

    // Reads question text
    public string ReadQuestionText(int questionNumber)
    {
        Console.Write($"Question {questionNumber}: ");
        return Console.ReadLine() ?? "";
    }

    // Reads answer options
    public string ReadAnswerOption(int optionNumber)
    {
        Console.Write($"Option {optionNumber}: ");
        return Console.ReadLine() ?? "";
    }

    // Reads the correct answer number
    public int ReadCorrectAnswer(int optionCount)
    {
        while (true)
        {
            Console.Write("Enter the number of the correct answer: ");

            if (int.TryParse(Console.ReadLine(), out int answer)
                && answer >= 1
                && answer <= optionCount)
            {
                return answer;
            }

            Console.WriteLine("Invalid answer number.");
        }
    }

    // Reads a quiz ID
    public int ReadQuizId()
    {
        Console.Write("Enter quiz ID: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            return id;
        }

        return -1;
    }

    // Displays quiz information
    public void ShowQuizDetails(Quiz quiz)
    {
        Console.WriteLine($"\nTitle: {quiz.Title}");
        Console.WriteLine($"Description: {quiz.Description}");
        Console.WriteLine($"Creator: {quiz.CreatorUsername}");
        Console.WriteLine($"Visibility: {quiz.Visibility}");
        Console.WriteLine($"Status: {quiz.Status}");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            Console.WriteLine(
                $"\nQuestion {i + 1}: {quiz.Questions[i].Text}");

            for (int j = 0;
                 j < quiz.Questions[i].AnswerOptions.Count;
                 j++)
            {
                Console.WriteLine(
                    $"{j + 1}. {quiz.Questions[i].AnswerOptions[j].Text}");
            }
        }
    }

    // Displays a message
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}
