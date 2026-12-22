
using System;
using System.Collections.Generic;
using System.Linq;

public class QuizService
{
    private readonly AppData data;
    private readonly JsonDataStore store;

    public QuizService(AppData data, JsonDataStore store)
    {
        this.data = data;
        this.store = store;
    }

    // CREATE QUIZ
    public Quiz? CreateQuiz(
        string title,
        string description,
        string creatorUsername,
        Visibility visibility,
        int? timeLimit,
        List<Question> questions)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return null;
        }

        if (questions == null || questions.Count == 0)
        {
            return null;
        }

        foreach (Question question in questions)
        {
            if (question.AnswerOptions.Count < 2)
            {
                return null;
            }

            int correctAnswers = question.AnswerOptions.Count(
                answer => answer.IsCorrect);

            if (correctAnswers != 1)
            {
                return null;
            }
        }

        int quizId = 1;

        if (data.Quizzes.Count > 0)
        {
            quizId = data.Quizzes.Max(quiz => quiz.Id) + 1;
        }

        int questionId = 1;
        int answerId = 1;

        foreach (Question existingQuestion in
                 data.Quizzes.SelectMany(quiz => quiz.Questions))
        {
            if (existingQuestion.Id >= questionId)
            {
                questionId = existingQuestion.Id + 1;
            }

            foreach (AnswerOption existingAnswer in
                     existingQuestion.AnswerOptions)
            {
                if (existingAnswer.Id >= answerId)
                {
                    answerId = existingAnswer.Id + 1;
                }
            }
        }

        foreach (Question question in questions)
        {
            question.Id = questionId++;

            foreach (AnswerOption answer in question.AnswerOptions)
            {
                answer.Id = answerId++;
            }
        }

        Quiz newQuiz = new Quiz
        {
            Id = quizId,
            Title = title,
            Description = description,
            CreatorUsername = creatorUsername,
            Visibility = visibility,
            Status = QuizStatus.Draft,
            TimeLimit = timeLimit,
            Questions = questions
        };

        data.Quizzes.Add(newQuiz);
        store.Save(data);

        return newQuiz;
    }

    // GET PUBLIC QUIZZES
    public List<Quiz> GetPublicQuizzes()
    {
        return data.Quizzes
            .Where(quiz =>
                quiz.Visibility == Visibility.Public &&
                quiz.Status == QuizStatus.Published)
            .ToList();
    }

    // GET USER QUIZZES
    public List<Quiz> GetUserQuizzes(string username)
    {
        return data.Quizzes
            .Where(quiz =>
                quiz.CreatorUsername == username)
            .ToList();
    }

    // GET QUIZ BY ID
    public Quiz? GetQuizById(int quizId)
    {
        return data.Quizzes.FirstOrDefault(
            quiz => quiz.Id == quizId);
    }

    // PUBLISH QUIZ
    public bool PublishQuiz(int quizId, string username)
    {
        Quiz? quiz = GetQuizById(quizId);

        if (quiz == null || quiz.CreatorUsername != username)
        {
            return false;
        }

        if (quiz.Questions.Count == 0)
        {
            return false;
        }

        quiz.Status = QuizStatus.Published;
        store.Save(data);

        return true;
    }

    // EDIT QUIZ
    public bool EditQuiz(
        int quizId,
        string username,
        string newTitle,
        string newDescription)
    {
        Quiz? quiz = GetQuizById(quizId);

        if (quiz == null || quiz.CreatorUsername != username)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(newTitle))
        {
            return false;
        }

        quiz.Title = newTitle;
        quiz.Description = newDescription;

        store.Save(data);

        return true;
    }

    // DELETE QUIZ
    public bool DeleteQuiz(int quizId, string username)
    {
        Quiz? quiz = GetQuizById(quizId);

        if (quiz == null || quiz.CreatorUsername != username)
        {
            return false;
        }

        data.Quizzes.Remove(quiz);
        store.Save(data);

        return true;
    }

    // TAKE QUIZ AND SAVE RESULT
    public QuizAttempt? SubmitAnswers(
        int quizId,
        string studentUsername,
        Dictionary<int, int> selectedAnswers)
    {
        Quiz? quiz = GetQuizById(quizId);

        if (quiz == null || quiz.Status != QuizStatus.Published)
        {
            return null;
        }

        bool hasAccess =
            quiz.Visibility == Visibility.Public ||
            quiz.CreatorUsername == studentUsername;

        if (!hasAccess)
        {
            return null;
        }

        int score = 0;

        foreach (Question question in quiz.Questions)
        {
            if (!selectedAnswers.ContainsKey(question.Id))
            {
                continue;
            }

            int selectedAnswerId = selectedAnswers[question.Id];

            AnswerOption? selectedAnswer =
                question.AnswerOptions.FirstOrDefault(
                    answer => answer.Id == selectedAnswerId);

            if (selectedAnswer != null && selectedAnswer.IsCorrect)
            {
                score++;
            }
        }

        QuizAttempt attempt = new QuizAttempt
        {
            Id = data.QuizAttempts.Count > 0
                ? data.QuizAttempts.Max(a => a.Id) + 1
                : 1,

            QuizId = quiz.Id,
            StudentUsername = studentUsername,
            Score = score,
            MaxScore = quiz.Questions.Count,
            CompletedAt = DateTime.Now
        };

        data.QuizAttempts.Add(attempt);
        store.Save(data);

        return attempt;
    }

    // GET USER RESULTS
    public List<QuizAttempt> GetUserAttempts(string username)
    {
        return data.QuizAttempts
            .Where(attempt =>
                attempt.StudentUsername == username)
            .ToList();
    }
}
