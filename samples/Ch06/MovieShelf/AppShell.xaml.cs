namespace MovieShelf;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Ez a két oldal nem fül: útvonal kell hozzájuk, hogy a GoToAsync() odataláljon.
        Routing.RegisterRoute(nameof(MovieDetailsPage), typeof(MovieDetailsPage));
        Routing.RegisterRoute(nameof(AddMoviePage), typeof(AddMoviePage));
    }
}
