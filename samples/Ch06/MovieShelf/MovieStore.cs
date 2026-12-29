using System.Collections.ObjectModel;

namespace MovieShelf;

// 6.2 feladat: a közös adattár. A static miatt egyetlen lista van, minden oldal ezt látja.
public static class MovieStore
{
    public static ObservableCollection<Movie> Movies { get; } = new();

    // Az app saját mappája: a polc az app bezárása után is megmarad.
    static string filePath = Path.Combine(FileSystem.AppDataDirectory, "movies.txt");

    public static void Load()
    {
        // Már betöltöttük: különben minden film kétszer kerülne a polcra.
        if (Movies.Count > 0)
        {
            return;
        }

        // Első indítás: még nincs mentett fájl, három mintafilm kerül a polcra.
        if (!File.Exists(filePath))
        {
            Movies.Add(new Movie
            {
                Title = "Kontroll", Year = 2003, Genre = "thriller", Rating = 8,
            });
            Movies.Add(new Movie
            {
                Title = "Macskafogó", Year = 1986, Genre = "animáció", Rating = 9,
            });
            Movies.Add(new Movie
            {
                Title = "A tanú", Year = 1969, Genre = "szatíra", Rating = 9,
            });
            return;
        }

        foreach (string line in File.ReadAllLines(filePath))
        {
            // Egy sor egy film, a mezőket pontosvessző választja el. Mentéskor ezért nem
            // maradhat pontosvessző vagy sortörés a szövegekben (AddMoviePage).
            string[] parts = line.Split(';');

            Movies.Add(new Movie
            {
                Title = parts[0],
                Year = int.Parse(parts[1]),
                Genre = parts[2],
                Rating = int.Parse(parts[3]),
                Note = parts[4],
            });
        }
    }

    public static void Save()
    {
        List<string> lines = Movies
            .Select(m => $"{m.Title};{m.Year};{m.Genre};{m.Rating};{m.Note}")
            .ToList();

        File.WriteAllLines(filePath, lines);
    }
}
