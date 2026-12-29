using System.Globalization;
using System.Text.Json.Serialization;

namespace TripPlanner.Models;

// Az Open-Meteo válasza: ebből az appból csak a napi előrejelzés kell.
public class ForecastResponse
{
    public DailyForecast? Daily { get; set; }
}

// Négy párhuzamos tömb: az azonos indexű elemek egy naphoz tartoznak.
public class DailyForecast
{
    public List<DateTime> Time { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = new();
}

// Egy nap a képernyőn: ezt adja vissza a WeatherService.
public class ForecastDay
{
    static CultureInfo hungarian = new("hu-HU");

    public DateTime Date { get; set; }
    public string Description { get; set; } = "";
    public double Min { get; set; }
    public double Max { get; set; }

    public string Day => Date.ToString("MMM d., dddd", hungarian);
    public string Range => $"{(int)Math.Round(Min)} / {(int)Math.Round(Max)} °C";
}
