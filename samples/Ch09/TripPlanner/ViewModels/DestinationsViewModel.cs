using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TripPlanner.Models;
using TripPlanner.Pages;
using TripPlanner.Services;

namespace TripPlanner.ViewModels;

// 9.2 és 9.3 feladat: az úti célok oldalának állapota és műveletei.
public partial class DestinationsViewModel : ObservableObject
{
    DestinationStore store;

    // Az adattárat a rendszer adja át (dependency injection).
    public DestinationsViewModel(DestinationStore store)
    {
        this.store = store;
    }

    [ObservableProperty]
    // Az értesítő kódot az [ObservableProperty] attribútum alapján a csomag írja meg.
    public partial List<Destination> Destinations { get; set; } = new();

    [ObservableProperty]
    public partial string FilterText { get; set; } = "";

    public async Task LoadAsync()
    {
        await store.LoadAsync();
        ApplyFilter();
    }

    // A csomag hívja meg, valahányszor a FilterText megváltozik.
    partial void OnFilterTextChanged(string value)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string text = (FilterText ?? "").Trim();

        Destinations = store.Destinations
            .Where(d => d.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || d.Region.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(d => d.Elevation)
            .ToList();
    }

    [ObservableProperty]
    public partial Destination? SelectedDestination { get; set; }

    [RelayCommand]
    private async Task OpenAsync()
    {
        Destination? destination = SelectedDestination;

        if (destination == null)
        {
            return;
        }

        // Visszalépés után ugyanaz a kártya újra választható legyen.
        SelectedDestination = null;

        Dictionary<string, object> parameters = new()
        {
            { "Destination", destination },
        };

        await Shell.Current.GoToAsync(nameof(DestinationDetailsPage), parameters);
    }
}
