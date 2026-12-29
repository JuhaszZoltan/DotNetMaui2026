using System.Globalization;
using System.Net;
using System.Text.Json;

namespace Trails;

public partial class AddTrailPage : ContentPage
{
    public AddTrailPage()
    {
        InitializeComponent();
    }

    private async void OnSendClicked(object? sender, EventArgs e)
    {
        // A 14,5 és a 14.5 is jó legyen, akármilyen nyelvű a telefon.
        string lengthText = (lengthEntry.Text ?? "").Replace(',', '.');

        if (!double.TryParse(lengthText, CultureInfo.InvariantCulture, out double length))
        {
            await DisplayAlertAsync("Hibás adat", "A hossz nem szám.", "Rendben");
            return;
        }

        Trail trail = new()
        {
            Name = (nameEntry.Text ?? "").Trim(),
            Region = (regionEntry.Text ?? "").Trim(),
            LengthKm = length,
            IsCircular = circularSwitch.IsToggled,
        };

        // Amíg a kérés tart, ne lehessen kétszer elküldeni.
        sendButton.IsEnabled = false;

        try
        {
            // Üres szöveg: sikerült. Különben a szerver hibaüzenete: az ellenőrzést ő végzi.
            string error = await TrailService.AddAsync(trail);

            if (error == "")
            {
                await DisplayAlertAsync("Kész", $"Felvéve: {trail.Name}", "Rendben");
                nameEntry.Text = "";
                regionEntry.Text = "";
                lengthEntry.Text = "";
                circularSwitch.IsToggled = false;
            }
            else
            {
                await DisplayAlertAsync("A szerver válasza", error, "Rendben");
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Hiba", "A szerver nem érhető el.", "Rendben");
        }
        catch (WebException)
        {
            await DisplayAlertAsync("Hiba", "A szerver nem érhető el.", "Rendben");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync("Hiba", "A szerver nem válaszolt időben.", "Rendben");
        }
        catch (JsonException)
        {
            await DisplayAlertAsync("Hiba", "A szerver válasza nem értelmezhető.", "Rendben");
        }
        // Siker és hiba után is újra használható a gomb.
        finally
        {
            sendButton.IsEnabled = true;
        }
    }
}
