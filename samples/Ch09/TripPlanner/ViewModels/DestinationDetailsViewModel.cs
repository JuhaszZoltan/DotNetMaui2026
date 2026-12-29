using System.Net;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TripPlanner.Models;
using TripPlanner.Services;

namespace TripPlanner.ViewModels;

// 9.3 és 9.4 feladat: egy úti cél adatlapja, az előrejelzés és a tervezés.
public partial class DestinationDetailsViewModel : ObservableObject, IQueryAttributable
{
    WeatherService weatherService;
    TripStore tripStore;

    public DestinationDetailsViewModel(WeatherService weatherService, TripStore tripStore)
    {
        this.weatherService = weatherService;
        this.tripStore = tripStore;
    }

    [ObservableProperty]
    public partial Destination Destination { get; set; } = new();

    [ObservableProperty]
    public partial List<ForecastDay> Days { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string WeatherStatus { get; set; } = "";

    // A Shell a navigációs adatot az oldal ViewModeljének is átadja.
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Destination = (Destination)query["Destination"];

        await LoadForecastAsync();
    }

    private async Task LoadForecastAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            WeatherStatus = "Nincs internetkapcsolat, az előrejelzés nem érhető el.";
            return;
        }

        // A forgó jelzés erre a tulajdonságra van kötve.
        IsBusy = true;
        WeatherStatus = "";

        try
        {
            Days = await weatherService.GetForecastAsync(Destination);
        }
        // Hiba esetén csak az állapotszöveg változik: az adatlap többi része használható marad.
        catch (HttpRequestException)
        {
            WeatherStatus = "Az időjárás-szolgáltatás most nem érhető el.";
        }
        catch (WebException)
        {
            WeatherStatus = "Az időjárás-szolgáltatás most nem érhető el.";
        }
        catch (TaskCanceledException)
        {
            WeatherStatus = "Az időjárás-szolgáltatás nem válaszolt időben.";
        }
        catch (JsonException)
        {
            WeatherStatus = "Az időjárás-szolgáltatás válasza nem értelmezhető.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Ezeket csak a felhasználó írja a felületen át, ezért nem kell értesítő tulajdonság.
    public DateTime MinimumDate { get; } = DateTime.Today;
    public DateTime? Date { get; set; } = DateTime.Today.AddDays(1);
    public string Note { get; set; } = "";

    [RelayCommand]
    // Ebből a metódusból készül a PlanCommand parancs.
    private async Task PlanAsync()
    {
        Trip trip = new()
        {
            DestinationName = Destination.Name,
            Region = Destination.Region,
            Date = Date ?? DateTime.Today,
            Note = (Note ?? "").Trim(),
        };

        tripStore.Add(trip);

        await Shell.Current.DisplayAlertAsync(
            "Tervbe véve", $"{trip.DestinationName}: {trip.DateText}", "Rendben");
        await Shell.Current.GoToAsync("..");
    }
}
