using System.Globalization;
using System.Net.Http.Json;
using TripPlanner.Models;

namespace TripPlanner.Services;

// 9.3 feladat: az előrejelzés lekérése. Kivételt nem kezel: azt a hívó ViewModel írja ki.
public class WeatherService
{
    HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(10),
    };

    public async Task<List<ForecastDay>> GetForecastAsync(Destination destination)
    {
        // A szám nyelvtől függetlenül tizedesponttal kerül a címbe.
        string latitude = destination.Latitude.ToString(CultureInfo.InvariantCulture);
        string longitude = destination.Longitude.ToString(CultureInfo.InvariantCulture);

        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={latitude}&longitude={longitude}"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min"
            + "&timezone=auto";

        ForecastResponse? response = await client.GetFromJsonAsync<ForecastResponse>(url);
        List<ForecastDay> days = new();

        if (response == null || response.Daily == null)
        {
            return days;
        }

        DailyForecast daily = response.Daily;

        // A négy párhuzamos tömbből napok listája lesz.
        for (int i = 0; i < daily.Time.Count; i++)
        {
            days.Add(new ForecastDay
            {
                Date = daily.Time[i],
                Description = Describe(daily.WeatherCode[i]),
                Min = daily.TemperatureMin[i],
                Max = daily.TemperatureMax[i],
            });
        }

        return days;
    }

    // Az időjárás nemzetközi kódja magyarul (7.2 feladat).
    private string Describe(int code)
    {
        return code switch
        {
            0 => "derült",
            1 or 2 => "kevés felhő",
            3 => "borult",
            45 or 48 => "köd",
            >= 51 and <= 57 => "szitálás",
            >= 61 and <= 67 => "eső",
            >= 71 and <= 77 => "havazás",
            >= 80 and <= 82 => "zápor",
            85 or 86 => "hózápor",
            >= 95 => "zivatar",
            _ => "ismeretlen",
        };
    }
}
