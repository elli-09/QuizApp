public class Flashcard
{
    public int Id { get; set; }

    public string Front { get; set; }

    public string Back { get; set; }

    public Flashcard()
    {
        Front = "";
        Back = "";
    }
}