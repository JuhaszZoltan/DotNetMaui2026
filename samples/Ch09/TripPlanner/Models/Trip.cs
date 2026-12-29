using System.Globalization;
using System.Text.Json.Serialization;

namespace TripPlanner.Models;

// Egy tervbe vett túra.
public class Trip
{
    static CultureInfo hungarian = new("hu-HU");

    public string DestinationName { get; set; } = "";
    public string Region { get; set; } = "";
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";

    // Csak megjelenítésre való, a dátumból bármikor előáll: a fájlba nem kerül be.
    [JsonIgnore]
    public string DateText => Date.ToString("yyyy. MMMM d., dddd", hungarian);
}
