using System.Text.Json;
using TripPlanner.Models;

namespace TripPlanner.Services;

// 9.2 feladat: az úti célok tára. Nem static: a ViewModel a konstruktorában kapja meg.
public class DestinationStore
{
    public List<Destination> Destinations { get; private set; } = new();

    public async Task LoadAsync()
    {
        // Egyszer olvassuk be, utána a memóriából szolgál ki.
        if (Destinations.Count > 0)
        {
            return;
        }

        using Stream stream = await FileSystem.OpenAppPackageFileAsync("destinations.json");

        // A Web beállítás nem különbözteti meg a kis- és nagybetűt: a name és a Name összetalál.
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        List<Destination>? loaded =
            await JsonSerializer.DeserializeAsync<List<Destination>>(stream, options);

        Destinations = loaded ?? new List<Destination>();
    }
}
