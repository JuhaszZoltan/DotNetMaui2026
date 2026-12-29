using System.Net;
using System.Net.Http.Json;

namespace Trails;

// Minden kérés, amely a TrailsApi szervernek szól. A szerver címe csak itt áll.
public static class TrailService
{
    // Az emulátorból a fejlesztői gép címe 10.0.2.2: ott a localhost magát az emulátort jelenti.
    static string baseAddress = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5080"
        : "http://localhost:5080";

    static HttpClient client = new()
    {
        BaseAddress = new Uri(baseAddress),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public static async Task<List<Trail>> GetAllAsync(string region)
    {
        string url = "api/trails";

        if (region != "")
        {
            // Az ékezetet és a szóközt kódolni kell, mielőtt a címbe kerül.
            url += $"?region={Uri.EscapeDataString(region)}";
        }

        List<Trail>? trails = await client.GetFromJsonAsync<List<Trail>>(url);

        return trails ?? new List<Trail>();
    }

    public static async Task<string> AddAsync(Trail trail)
    {
        // Hibakódnál ez a metódus nem dob kivételt: a státuszkódot nekünk kell megnézni.
        HttpResponseMessage response = await client.PostAsJsonAsync("api/trails", trail);

        if (response.IsSuccessStatusCode)
        {
            return "";
        }

        if (response.StatusCode != HttpStatusCode.BadRequest)
        {
            return $"A szerver hibát jelzett: {(int)response.StatusCode}";
        }

        ValidationProblem? problem =
            await response.Content.ReadFromJsonAsync<ValidationProblem>();

        if (problem == null || problem.Errors.Count == 0)
        {
            return "A szerver nem fogadta el az adatokat.";
        }

        // A mezőnkénti üzenettömbökből egyetlen szöveg lesz, soronként egy üzenettel.
        return string.Join("\n", problem.Errors.Values.SelectMany(messages => messages));
    }
}
