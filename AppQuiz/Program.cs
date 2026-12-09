using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
internal class Program
{
    private static readonly string UserDataFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "QuizApp",
        "users.json");

    private static List<User> LoadUsers()
    {
        if (!File.Exists(UserDataFilePath))
        {
            return new List<User>();
        }

        string json = File.ReadAllText(UserDataFilePath);
        return JsonSerializer.Deserialize<List<User>>(json)
            ?? throw new InvalidDataException("The saved user data file does not contain a user list.");
    }

    private static void SaveUsers(List<User> users)
    {
        string? directory = Path.GetDirectoryName(UserDataFilePath);
        if (string.IsNullOrEmpty(directory))
        {
            throw new InvalidOperationException("The user data directory could not be determined.");
        }

        Directory.CreateDirectory(directory);
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(UserDataFilePath, json);
    }

    private static bool TryReadChoice(out int choice)
    {
        return int.TryParse(Console.ReadLine(), out choice);
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("This value is required.");
        }
    }

    class Admin
    {
        private readonly List<User> users;
        private readonly Quiz quizzes;

        public Admin(List<User> users, Quiz quizzes)
        {
            this.users = users;
            this.quizzes = quizzes;
        }

        public void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("Admin Menu");
                Console.WriteLine("1. View Users");
                Console.WriteLine("2. Add User");
                Console.WriteLine("3. Remove User");
                Console.WriteLine("4. Manage quizzes");
                Console.WriteLine("5. Exit");

                if (!TryReadChoice(out int choice))
                {
                    Console.WriteLine("Enter a number from the menu.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        if (users.Count == 0)
                        {
                            Console.WriteLine("No users found.");
                            break;
                        }

                        foreach (User user in users)
                        {
                            Console.WriteLine($"{user.Name} ({user.Username})");
                        }
                        break;
                    case 2:
                        Console.Write("Enter name: ");
                        string name = Console.ReadLine() ?? string.Empty;
                        Console.Write("Enter username: ");
                        string username = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username))
                        {
                            Console.WriteLine("Name and username are required.");
                            break;
                        }

                        if (users.Any(user => string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase)))
                        {
                            Console.WriteLine("That username already exists.");
                            break;
                        }

                        Console.Write("Enter age: ");
                        if (!int.TryParse(Console.ReadLine(), out int age))
                        {
                            Console.WriteLine("Enter a valid age.");
                            break;
                        }

                        Console.Write("Enter email: ");
                        string email = Console.ReadLine() ?? string.Empty;

                        users.Add(new User(name, username, age, email));
                        SaveUsers(users);
                        Console.WriteLine("User added and saved.");
                        break;
                    case 3:
                        Console.Write("Enter the username to remove: ");
                        string removeUsername = Console.ReadLine() ?? string.Empty;
                        User? userToRemove = users.FirstOrDefault(user =>
                            string.Equals(user.Username, removeUsername, StringComparison.OrdinalIgnoreCase));

                        if (userToRemove == null)
                        {
                            Console.WriteLine("User not found.");
                            break;
                        }

                        users.Remove(userToRemove);
                        SaveUsers(users);
                        Console.WriteLine("User removed and changes saved.");
                        break;
                    case 4:
                        quizzes.AdminMenu();
                        break;
                    case 5:
                        SaveUsers(users);
                        Console.WriteLine("Returning to role selection...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }

    class User
    {
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;

        public User(string name, string username, int age, string email)
        {
            Name = name;
            Username = username;
            Age = age;
            Email = email;
        }
    }

    class UserMenu
    {
        private readonly List<User> users;
        private readonly Quiz quizzes;

        public UserMenu(List<User> users, Quiz quizzes)
        {
            this.users = users;
            this.quizzes = quizzes;
        }

        public void MenuUser()
        {
            Console.Write("Enter your username: ");
            string username = Console.ReadLine() ?? string.Empty;
            User? currentUser = users.FirstOrDefault(user =>
                string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase));

            if (currentUser == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            while (true)
            {
                Console.WriteLine("User Menu");
                Console.WriteLine("1. View Profile");
                Console.WriteLine("2. Edit Profile");
                Console.WriteLine("3. View available quizzes");
                Console.WriteLine("4. Take a quiz");
                Console.WriteLine("5. Return to role selection");

                if (!TryReadChoice(out int choice))
                {
                    Console.WriteLine("Enter a number from the menu.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"Name: {currentUser.Name}");
                        Console.WriteLine($"Username: {currentUser.Username}");
                        Console.WriteLine($"Age: {currentUser.Age}");
                        Console.WriteLine($"Email: {currentUser.Email}");
                        break;
                    case 2:
                        EditProfile(currentUser);
                        SaveUsers(users);
                        Console.WriteLine("Profile changes saved.");
                        break;
                    case 3:
                        quizzes.ViewAvailableQuizzes();
                        break;
                    case 4:
                        quizzes.TakeQuiz();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        private void EditProfile(User user)
        {
            Console.Write($"Name ({user.Name}; leave blank to keep): ");
            string name = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(name))
            {
                user.Name = name;
            }

            Console.Write($"Username ({user.Username}; leave blank to keep): ");
            string username = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(username))
            {
                bool usernameExists = users.Any(other =>
                    other != user && string.Equals(other.Username, username, StringComparison.OrdinalIgnoreCase));
                if (usernameExists)
                {
                    Console.WriteLine("That username already exists; the current username was kept.");
                }
                else
                {
                    user.Username = username;
                }
            }

            Console.Write($"Age ({user.Age}; leave blank to keep): ");
            string ageInput = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ageInput))
            {
                if (int.TryParse(ageInput, out int age))
                {
                    user.Age = age;
                }
                else
                {
                    Console.WriteLine("Invalid age; the current age was kept.");
                }
            }

            Console.Write($"Email ({user.Email}; leave blank to keep): ");
            string email = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(email))
            {
                user.Email = email;
            }
        }
    }
    class Quiz
    {
        private readonly List<QuizRecord> quizzes = new();
        private int nextQuizId = 1;

        public void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("Quiz Menu");
                Console.WriteLine("1. Create quiz");
                Console.WriteLine("2. View quiz details");
                Console.WriteLine("3. Edit quiz");
                Console.WriteLine("4. Show total quiz count");
                Console.WriteLine("5. Return to admin menu");

                if (!TryReadChoice(out int choice))
                {
                    Console.WriteLine("Enter a number from the menu.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateQuiz();
                        break;
                    case 2:
                        ViewQuizDetails();
                        break;
                    case 3:
                        EditQuiz();
                        break;
                    case 4:
                        Console.WriteLine($"Total quizzes: {quizzes.Count}");
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        private void CreateQuiz()
        {
            string subject = ReadRequiredText("Enter quiz subject: ");
            Console.Write("Enter number of questions: ");
            if (!TryReadChoice(out int questionCount) || questionCount <= 0)
            {
                Console.WriteLine("The number of questions must be a positive whole number. Quiz was not created.");
                return;
            }

            var questions = new List<QuizQuestion>();
            for (int i = 0; i < questionCount; i++)
            {
                Console.WriteLine($"Question {i + 1}");
                string text = ReadRequiredText("Question: ");
                string correctAnswer = ReadRequiredText("Correct answer: ");
                questions.Add(new QuizQuestion(text, correctAnswer));
            }

            var quiz = new QuizRecord(nextQuizId++, subject, questions);
            quizzes.Add(quiz);
            Console.WriteLine($"Quiz created. ID: {quiz.Id}");
        }

        private void ViewQuizDetails()
        {
            QuizRecord? quiz = SelectQuiz("view");
            if (quiz == null)
            {
                return;
            }

            Console.WriteLine($"Quiz ID: {quiz.Id}");
            Console.WriteLine($"Subject: {quiz.Subject}");
            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
                Console.WriteLine($"   Correct answer: {quiz.Questions[i].CorrectAnswer}");
            }
        }

        private void EditQuiz()
        {
            QuizRecord? quiz = SelectQuiz("edit");
            if (quiz == null)
            {
                return;
            }

            while (true)
            {
                Console.WriteLine($"Editing quiz {quiz.Id} - {quiz.Subject}");
                Console.WriteLine("1. Edit subject");
                Console.WriteLine("2. Edit a question and its correct answer");
                Console.WriteLine("3. Finish editing");

                if (!TryReadChoice(out int choice))
                {
                    Console.WriteLine("Enter a number from the menu.");
                    continue;
                }

                if (choice == 1)
                {
                    quiz.Subject = ReadRequiredText("Enter the new subject: ");
                    Console.WriteLine("Subject updated.");
                }
                else if (choice == 2)
                {
                    for (int i = 0; i < quiz.Questions.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
                    }

                    Console.Write("Enter the question number to edit: ");
                    if (!TryReadChoice(out int questionNumber) ||
                        questionNumber < 1 ||
                        questionNumber > quiz.Questions.Count)
                    {
                        Console.WriteLine("Invalid question number.");
                        continue;
                    }

                    QuizQuestion question = quiz.Questions[questionNumber - 1];
                    question.Text = ReadRequiredText("Enter the new question: ");
                    question.CorrectAnswer = ReadRequiredText("Enter the new correct answer: ");
                    Console.WriteLine("Question updated.");
                }
                else if (choice == 3)
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }

        public void ViewAvailableQuizzes()
        {
            QuizRecord? quiz = SelectQuiz("view");
            if (quiz == null)
            {
                return;
            }

            Console.WriteLine($"Quiz ID: {quiz.Id}");
            Console.WriteLine($"Subject: {quiz.Subject}");
            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
            }
        }

        public void TakeQuiz()
        {
            QuizRecord? quiz = SelectQuiz("take");
            if (quiz == null)
            {
                return;
            }

            var answers = new List<string>();
            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
                Console.Write("Your answer: ");
                answers.Add(Console.ReadLine()?.Trim() ?? string.Empty);
            }

            int score = 0;
            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                if (string.Equals(
                    answers[i],
                    quiz.Questions[i].CorrectAnswer,
                    StringComparison.OrdinalIgnoreCase))
                {
                    score++;
                }
            }

            Console.WriteLine($"Your score: {score}/{quiz.Questions.Count}");
            Console.WriteLine("Answer review:");
            for (int i = 0; i < quiz.Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. Correct answer: {quiz.Questions[i].CorrectAnswer}");
                Console.WriteLine($"   Your answer: {answers[i]}");
            }
        }

        private QuizRecord? SelectQuiz(string action)
        {
            if (quizzes.Count == 0)
            {
                Console.WriteLine("No quizzes are available.");
                return null;
            }

            Console.WriteLine("Available quizzes:");
            foreach (QuizRecord quiz in quizzes)
            {
                Console.WriteLine($"ID {quiz.Id}: {quiz.Subject} ({quiz.Questions.Count} questions)");
            }

            Console.Write($"Enter the quiz ID to {action}: ");
            if (!TryReadChoice(out int quizId))
            {
                Console.WriteLine("Invalid quiz ID.");
                return null;
            }

            QuizRecord? selectedQuiz = quizzes.FirstOrDefault(quiz => quiz.Id == quizId);
            if (selectedQuiz == null)
            {
                Console.WriteLine("Quiz not found.");
            }

            return selectedQuiz;
        }
    }

    class QuizRecord
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public List<QuizQuestion> Questions { get; set; }

        public QuizRecord(int id, string subject, List<QuizQuestion> questions)
        {
            Id = id;
            Subject = subject;
            Questions = questions;
        }
    }

    class QuizQuestion
    {
        public string Text { get; set; }
        public string CorrectAnswer { get; set; }

        public QuizQuestion(string text, string correctAnswer)
        {
            Text = text;
            CorrectAnswer = correctAnswer;
        }
    }

    static void Main(string[] args)
    {
        List<User> users = LoadUsers();
        var quizzes = new Quiz();

        while (true)
        {
            Console.WriteLine("Welcome to my app");
            Console.WriteLine("Choose your role: ");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. User");
            Console.WriteLine("3. Exit");

            if (!TryReadChoice(out int role))
            {
                Console.WriteLine("Enter a number from the menu.");
                continue;
            }

            if (role == 1)
            {
                Console.WriteLine("Welcome Admin");
                new Admin(users, quizzes).AdminMenu();
            }
            else if (role == 2)
            {
                Console.WriteLine("Welcome User");
                new UserMenu(users, quizzes).MenuUser();
            }
            else if (role == 3)
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid role.");
            }
        }
    }
}

