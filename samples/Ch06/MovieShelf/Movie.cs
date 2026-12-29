namespace MovieShelf;

// Egy film a polcon.
public class Movie
{
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string Genre { get; set; } = "";
    public int Rating { get; set; }
    public string Note { get; set; } = "";

    // A lista második sora: csak olvasható, a másik két tulajdonságból áll össze.
    public string Info => $"{Year} · {Genre}";
}
