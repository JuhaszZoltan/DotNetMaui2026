using TripPlanner.Pages;

namespace TripPlanner;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // A részletek oldal nem fül: útvonal kell hozzá.
        Routing.RegisterRoute(nameof(DestinationDetailsPage), typeof(DestinationDetailsPage));
    }
}
