using System.Collections.ObjectModel;
using System.Text.Json;
using TripPlanner.Models;

namespace TripPlanner.Services;

// 9.4 feladat: a tervek tára. Egyetlen példánya van (AddSingleton), ezért a két oldal ugyanazt
// látja.
public class TripStore
{
    public ObservableCollection<Trip> Trips { get; } = new();

    string filePath = Path.Combine(FileSystem.AppDataDirectory, "trips.json");
    // Üres lista kétféleképpen lehet: még nem töltöttünk be, vagy nincs terv. Ez különbözteti
    // meg.
    bool loaded = false;

    public void Load()
    {
        if (loaded)
        {
            return;
        }

        loaded = true;

        if (!File.Exists(filePath))
        {
            return;
        }

        string json = File.ReadAllText(filePath);
        List<Trip> trips = JsonSerializer.Deserialize<List<Trip>>(json) ?? new List<Trip>();

        foreach (Trip trip in trips.OrderBy(t => t.Date))
        {
            Trips.Add(trip);
        }
    }

    // Módosítás előtt mindig betöltünk: különben a mentés felülírná a fájl korábbi terveit.
    public void Add(Trip trip)
    {
        Load();

        // Megkeresi az új terv helyét: a lista mindig dátum szerint rendezett.
        int index = 0;

        while (index < Trips.Count && Trips[index].Date <= trip.Date)
        {
            index++;
        }

        Trips.Insert(index, trip);
        Save();
    }

    public void Remove(Trip trip)
    {
        Load();

        Trips.Remove(trip);
        Save();
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(Trips);
        File.WriteAllText(filePath, json);
    }
}
