using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TripPlanner.Models;
using TripPlanner.Services;

namespace TripPlanner.ViewModels;

// 9.4 feladat: a Terveim fül állapota és műveletei.
public partial class TripsViewModel : ObservableObject
{
    TripStore store;

    public TripsViewModel(TripStore store)
    {
        this.store = store;
        store.Load();
    }

    public ObservableCollection<Trip> Trips
    {
        // A tár gyűjteményét adja tovább: a másik oldalon felvett terv itt is azonnal
        // megjelenik.
        get { return store.Trips; }
    }

    [ObservableProperty]
    public partial Trip? SelectedTrip { get; set; }

    public string Summary
    {
        get
        {
            int upcoming = Trips.Count(t => t.Date >= DateTime.Today);

            return $"{Trips.Count} terv, ebből {upcoming} még előttünk van.";
        }
    }

    // A Summary számított érték: szólni kell, hogy a felület olvassa ki újra.
    public void Refresh()
    {
        OnPropertyChanged(nameof(Summary));
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        Trip? trip = SelectedTrip;

        if (trip == null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Törlés", "Előbb jelölj ki egy tervet a listában.", "Rendben");
            return;
        }

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Törlés", $"Biztosan törlöd: {trip.DestinationName}?", "Igen", "Nem");

        if (confirmed)
        {
            store.Remove(trip);
            SelectedTrip = null;
            Refresh();
        }
    }
}
