using System;

public class QuizAttempt
{
    public int Id { get; set; }

    public int QuizId { get; set; }

    public string Username { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public int Score { get; set; }

    public int MaxScore { get; set; }

    public QuizAttempt()
    {
        Username = "";
        StartedAt = DateTime.Now;
        Score = 0;
        MaxScore = 0;
    }
}