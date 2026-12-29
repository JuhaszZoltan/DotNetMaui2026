using System.Net;
using System.Text.Json;

namespace Weather;

public partial class MainPage : ContentPage
{
    List<City> cities = new()
    {
        new City { Name = "Balassagyarmat", Latitude = 48.08, Longitude = 19.30 },
        new City { Name = "Salgótarján", Latitude = 48.10, Longitude = 19.80 },
        new City { Name = "Budapest", Latitude = 47.50, Longitude = 19.04 },
        new City { Name = "Szeged", Latitude = 46.25, Longitude = 20.15 },
        new City { Name = "Reykjavík", Latitude = 64.15, Longitude = -21.94 },
        new City { Name = "Sydney", Latitude = -33.87, Longitude = 151.21 },
    };

    public MainPage()
    {
        InitializeComponent();

        cityPicker.ItemsSource = cities;
        // Kódból is kiváltja a SelectedIndexChanged eseményt, így az első lekérdezés magától
        // elindul.
        cityPicker.SelectedIndex = 0;
    }

    private async void OnCitySelectedIndexChanged(object? sender, EventArgs e)
    {
        await LoadAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadAsync();
    }

    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadAsync();
        // Enélkül a frissítés jelzése nem tűnne el.
        refreshView.IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        City city = (City)cityPicker.SelectedItem;

        // Ha a telefon szerint sincs net, nem várjuk ki az időkorlátot. A kérés ettől még
        // meghiúsulhat.
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ShowSaved(city, "Nincs internetkapcsolat.");
            return;
        }

        loadingIndicator.IsRunning = true;

        try
        {
            WeatherResponse? weather = await WeatherService.GetAsync(city);

            if (weather != null)
            {
                // A sikeres választ elmentjük: net nélkül ez jelenik majd meg.
                WeatherService.SaveLast(city, weather);
                Show(weather);
                statusLabel.Text = $"Frissítve: {DateTime.Now:HH:mm}";
            }
        }
        // Négyféle kivétel jöhet. Az app egyiknél sem áll le: a mentett adatot mutatja.
        catch (HttpRequestException)
        {
            ShowSaved(city, "A szerver nem érhető el.");
        }
        catch (WebException)
        {
            ShowSaved(city, "A szerver nem érhető el.");
        }
        catch (TaskCanceledException)
        {
            ShowSaved(city, "A szerver nem válaszolt időben.");
        }
        catch (JsonException)
        {
            ShowSaved(city, "A szerver válasza nem értelmezhető.");
        }
        // Siker és hiba után is lefut: a forgó jelzés nem maradhat bekapcsolva.
        finally
        {
            loadingIndicator.IsRunning = false;
        }
    }

    private void ShowSaved(City city, string problem)
    {
        WeatherResponse? saved = WeatherService.LoadLast(city);

        if (saved == null)
        {
            statusLabel.Text = $"{problem} Mentett adat sincs.";
            return;
        }

        Show(saved);
        statusLabel.Text = $"{problem} A legutóbb mentett adat látszik.";
    }

    private void Show(WeatherResponse weather)
    {
        if (weather.Current != null)
        {
            temperatureLabel.Text = $"{(int)Math.Round(weather.Current.Temperature)} °C";
            descriptionLabel.Text = WeatherCodes.Describe(weather.Current.WeatherCode);
            windLabel.Text = $"Szél: {weather.Current.WindSpeed:F0} km/h";
        }

        if (weather.Daily != null)
        {
            daysCollectionView.ItemsSource = WeatherService.ToDays(weather.Daily);
        }
    }
}
