using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace Weather;

// 7.2–7.4 feladat: a hálózati kérés és az utolsó válasz mentése.
public static class WeatherService
{
    // Az egész appban egyetlen HttpClient van. Tíz másodperc után feladja.
    static HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(10),
    };

    public static async Task<WeatherResponse?> GetAsync(City city)
    {
        // InvariantCulture: a szám magyar telefonon is tizedesponttal kerül a címbe.
        string latitude = city.Latitude.ToString(CultureInfo.InvariantCulture);
        string longitude = city.Longitude.ToString(CultureInfo.InvariantCulture);

        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={latitude}&longitude={longitude}"
            + "&current=temperature_2m,wind_speed_10m,weather_code"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min"
            + "&timezone=auto";

        return await client.GetFromJsonAsync<WeatherResponse>(url);
    }

    public static List<DayForecast> ToDays(DailyWeather daily)
    {
        List<DayForecast> days = new();

        // Az index köti össze a négy tömb összetartozó elemeit.
        for (int i = 0; i < daily.Time.Count; i++)
        {
            days.Add(new DayForecast
            {
                Date = daily.Time[i],
                WeatherCode = daily.WeatherCode[i],
                Min = daily.TemperatureMin[i],
                Max = daily.TemperatureMax[i],
            });
        }

        return days;
    }

    // Városonként külön fájl, az app saját mappájában.
    static string PathFor(City city)
    {
        return Path.Combine(FileSystem.AppDataDirectory, $"weather-{city.Name}.json");
    }

    public static void SaveLast(City city, WeatherResponse weather)
    {
        string json = JsonSerializer.Serialize(weather);
        File.WriteAllText(PathFor(city), json);
    }

    public static WeatherResponse? LoadLast(City city)
    {
        string path = PathFor(city);

        if (!File.Exists(path))
        {
            return null;
        }

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<WeatherResponse>(json);
    }
}
