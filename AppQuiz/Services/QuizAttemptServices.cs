
using System;
using System.Collections.Generic;
using System.Linq;

public class QuizAttemptService
{
    private readonly AppData data;
    private readonly JsonDataStore store;

    public QuizAttemptService(AppData data, JsonDataStore store)
    {
        this.data = data;
        this.store = store;
    }

    // Submits answers and calculates the result
    public QuizAttempt? SubmitAnswers(
        int quizId,
        string studentUsername,
        Dictionary<int, int> answers)
    {
        Quiz? quiz = data.Quizzes.FirstOrDefault(q => q.Id == quizId);

        if (quiz == null)
        {
            return null;
        }

        if (quiz.Status != QuizStatus.Published)
        {
            return null;
        }

        User? student = data.Users.FirstOrDefault(u =>
            string.Equals(
                u.Username,
                studentUsername,
                StringComparison.OrdinalIgnoreCase));

        if (student == null)
        {
            return null;
        }

        int score = 0;

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            Question question = quiz.Questions[i];

            if (!answers.ContainsKey(question.Id))
            {
                continue;
            }

            int selectedAnswerId = answers[question.Id];

            AnswerOption? selectedAnswer =
                question.AnswerOptions.FirstOrDefault(a =>
                    a.Id == selectedAnswerId);

            if (selectedAnswer == null)
            {
                return null;
            }

            if (selectedAnswer.IsCorrect)
            {
                score++;
            }
        }

        QuizAttempt attempt = new QuizAttempt();

        attempt.Id = data.QuizAttempts.Count + 1;
        attempt.QuizId = quizId;
        attempt.StudentUsername = student.Username;
        attempt.Score = score;
        attempt.MaxScore = quiz.Questions.Count;
        attempt.CompletedAt = DateTime.Now;

        data.QuizAttempts.Add(attempt);

        store.Save(data);

        return attempt;
    }

    // Gets all attempts made by a specific user
    public List<QuizAttempt> GetUserAttempts(string username)
    {
        return data.QuizAttempts
            .Where(a => string.Equals(
                a.StudentUsername,
                username,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Gets all attempts for a specific quiz
    public List<QuizAttempt> GetQuizAttempts(int quizId)
    {
        return data.QuizAttempts
            .Where(a => a.QuizId == quizId)
            .ToList();
    }

    // Calculates the average score for a quiz
    public double GetAverageScore(int quizId)
    {
        List<QuizAttempt> attempts = GetQuizAttempts(quizId);

        if (attempts.Count == 0)
        {
            return 0;
        }

        return attempts.Average(a =>
            a.MaxScore == 0 ? 0 : (double)a.Score / a.MaxScore * 100);
    }
}
