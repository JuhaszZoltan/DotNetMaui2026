using System.Net;
using System.Text.Json;

namespace Trails;

public partial class TrailsPage : ContentPage
{
    public TrailsPage()
    {
        InitializeComponent();

        regionPicker.ItemsSource = new string[] { "minden tájegység", "Mátra", "Bükk", "Pilis" };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Első megjelenés: a kiválasztás maga indítja a betöltést, ezért itt kilépünk, különben
        // kétszer töltene.
        if (regionPicker.SelectedIndex == -1)
        {
            regionPicker.SelectedIndex = 0;
            return;
        }

        await LoadAsync();
    }

    private async void OnRegionSelectedIndexChanged(object? sender, EventArgs e)
    {
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        string region = "";

        if (regionPicker.SelectedIndex > 0)
        {
            region = (string)regionPicker.SelectedItem;
        }

        statusLabel.Text = "Betöltés…";
        // Betöltés közben ne a régi szűrés eredménye látsszon.
        trailsCollectionView.ItemsSource = null;

        try
        {
            List<Trail> trails = await TrailService.GetAllAsync(region);

            trailsCollectionView.ItemsSource = trails;
            statusLabel.Text = $"{trails.Count} túra";
        }
        catch (HttpRequestException)
        {
            statusLabel.Text = "A szerver nem érhető el. Fut az API a gépeden?";
        }
        catch (WebException)
        {
            statusLabel.Text = "A szerver nem érhető el. Fut az API a gépeden?";
        }
        catch (TaskCanceledException)
        {
            statusLabel.Text = "A szerver nem válaszolt időben.";
        }
        catch (JsonException)
        {
            statusLabel.Text = "A szerver válasza nem értelmezhető.";
        }
    }
}
