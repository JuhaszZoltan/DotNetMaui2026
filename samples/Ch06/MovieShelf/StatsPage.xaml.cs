using System.Collections.ObjectModel;

namespace MovieShelf;

public partial class StatsPage : ContentPage
{
    public StatsPage()
    {
        InitializeComponent();
    }

    // Minden megjelenéskor újraszámol, mert közben változhatott a lista. A konstruktor csak
    // egyszer fut.
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ObservableCollection<Movie> movies = MovieStore.Movies;

        countLabel.Text = $"{movies.Count} film a polcon";

        // Üres listából nincs átlag és nincs legjobb film: az Average() kivételt dobna.
        if (movies.Count == 0)
        {
            averageLabel.Text = "";
            bestLabel.Text = "";
            genresCollectionView.ItemsSource = null;
            return;
        }

        Movie best = movies.MaxBy(m => m.Rating)!;

        averageLabel.Text = $"Átlagos értékelés: {movies.Average(m => m.Rating):F1}";
        bestLabel.Text = $"A legjobb: {best.Title} ({best.Rating}/10)";

        // Műfajonként egy csoport; elöl a leggyakoribb, azonos darabszámnál ábécérendben.
        genresCollectionView.ItemsSource = movies
            .GroupBy(m => m.Genre)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => $"{g.Key}: {g.Count()} film")
            .ToList();
    }
}
