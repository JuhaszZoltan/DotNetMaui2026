namespace MovieShelf;

// Az IQueryAttributable jelzi: ez az oldal navigációkor adatot vár.
public partial class MovieDetailsPage : ContentPage, IQueryAttributable
{
    // Az átvett film. Adattag, mert a törlésnek is kell.
    Movie movie = new();

    public MovieDetailsPage()
    {
        InitializeComponent();
    }

    // A Shell hívja meg az átadott adatokkal, közvetlenül a navigáció után.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        movie = (Movie)query["Movie"];

        titleLabel.Text = movie.Title;
        infoLabel.Text = movie.Info;
        ratingLabel.Text = $"Értékelés: {movie.Rating}/10";
        noteLabel.Text = movie.Note == "" ? "Nincs megjegyzés." : movie.Note;
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        // Törlés előtt mindig kérdezünk.
        bool confirmed = await DisplayAlertAsync(
            "Törlés", $"Biztosan törlöd: {movie.Title}?", "Igen", "Nem");

        if (!confirmed)
        {
            return;
        }

        MovieStore.Movies.Remove(movie);
        MovieStore.Save();

        // Egy szinttel vissza, a listához.
        await Shell.Current.GoToAsync("..");
    }
}
