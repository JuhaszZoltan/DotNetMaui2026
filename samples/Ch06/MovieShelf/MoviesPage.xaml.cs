namespace MovieShelf;

public partial class MoviesPage : ContentPage
{
    public MoviesPage()
    {
        InitializeComponent();

        MovieStore.Load();
        // Az ObservableCollection szól a listának a változásokról, ezért törlés vagy felvétel
        // után nem kell frissíteni.
        moviesCollectionView.ItemsSource = MovieStore.Movies;
    }

    private async void OnMoviesSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // A kijelölés megszüntetése is ide vezet: ilyenkor nincs kijelölt film.
        Movie? movie = (Movie?)moviesCollectionView.SelectedItem;

        if (movie == null)
        {
            return;
        }

        // Enélkül visszalépés után ugyanarra a filmre hiába koppintanál: a kijelölés nem
        // változna.
        moviesCollectionView.SelectedItem = null;

        // A következő oldalnak átadott adat: a kulcsot a fogadó oldal is ismeri.
        Dictionary<string, object> parameters = new()
        {
            { "Movie", movie },
        };

        await Shell.Current.GoToAsync(nameof(MovieDetailsPage), parameters);
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddMoviePage));
    }
}
