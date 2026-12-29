using System.Text.Json.Serialization;

namespace Weather;

// Az Open-Meteo válaszának alakja. Csak az van itt, ami az appnak kell.
public class WeatherResponse
{
    public CurrentWeather? Current { get; set; }
    public DailyWeather? Daily { get; set; }
}

public class CurrentWeather
{
    // A JSON neve és a tulajdonság neve eltér: az attribútum köti össze őket.
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
}

// Négy párhuzamos tömb: az azonos indexű elemek ugyanahhoz a naphoz tartoznak.
public class DailyWeather
{
    public List<DateTime> Time { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = new();
}
