using System;
using System.Collections.Generic;

public enum QuizVisibility
{
    Private,
    Public
}

public class Quiz
{
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string CreatorUsername { get; set; } = "";

    public QuizVisibility Visibility { get; set; }
    public QuizStatus Status { get; set; }

    public int? TimeLimit { get; set; }

    public List<Question> Questions { get; set; } = new();

    public Quiz()
    {
        Visibility = QuizVisibility.Private;
        Status = QuizStatus.Draft;
    }
}