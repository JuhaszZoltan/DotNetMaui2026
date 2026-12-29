using System.Globalization;

namespace Weather;

// Egy nap előrejelzése, a listában megjelenő szövegekkel együtt.
public class DayForecast
{
    // A nap neve akkor is magyar, ha a telefon nyelve más.
    static CultureInfo hungarian = new("hu-HU");

    public DateTime Date { get; set; }
    public int WeatherCode { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }

    public string Day => Date.ToString("MMM d., dddd", hungarian);
    public string Description => WeatherCodes.Describe(WeatherCode);
    public string Range => $"{(int)Math.Round(Min)} / {(int)Math.Round(Max)} °C";
}
