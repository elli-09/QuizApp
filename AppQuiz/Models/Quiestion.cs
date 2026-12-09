using System.Collections.Generic;

public class Question
{
    public int Id { get; set; }

    public string Text { get; set; }

    public List<AnswerOption> AnswerOptions { get; set; }

    public int Points { get; set; }

    public Question()
    {
        Text = "";
        AnswerOptions = new List<AnswerOption>();
        Points = 1;
    }
}