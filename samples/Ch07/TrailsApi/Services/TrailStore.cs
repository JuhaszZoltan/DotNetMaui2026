using TrailsApi.Models;

namespace TrailsApi.Services;

// Memóriában tárolt adatok. Újraindításkor visszaáll a kezdő 8 útvonal.
public class TrailStore
{
    private readonly List<Trail> trails =
    [
        new() { Id = 1, Name = "Kékestető körút", Region = "Mátra", LengthKm = 12.5, IsCircular = true },
        new() { Id = 2, Name = "Galya-tető gerincút", Region = "Mátra", LengthKm = 18.2, IsCircular = false },
        new() { Id = 3, Name = "Mátraházai erdei tanösvény", Region = "Mátra", LengthKm = 3.4, IsCircular = true },
        new() { Id = 4, Name = "Bükk-fennsík átkelés", Region = "Bükk", LengthKm = 24.0, IsCircular = false },
        new() { Id = 5, Name = "Szalajka-völgyi séta", Region = "Bükk", LengthKm = 6.8, IsCircular = true },
        new() { Id = 6, Name = "Kilátótól kilátóig", Region = "Bükk", LengthKm = 15.1, IsCircular = false },
        new() { Id = 7, Name = "Pilistetői kör", Region = "Pilis", LengthKm = 9.7, IsCircular = true },
        new() { Id = 8, Name = "Rövid sziklaösvény", Region = "Pilis", LengthKm = 0.9, IsCircular = false },
    ];

    private readonly Lock syncRoot = new();

    public List<Trail> GetAll(string? region)
    {
        lock (syncRoot)
        {
            if (string.IsNullOrWhiteSpace(region))
            {
                return [.. trails];
            }

            return trails
                .Where(trail => trail.Region.Equals(region, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }

    public Trail? GetById(int id)
    {
        lock (syncRoot)
        {
            return trails.FirstOrDefault(trail => trail.Id == id);
        }
    }

    public Trail Add(CreateTrailDto dto)
    {
        lock (syncRoot)
        {
            Trail trail = new()
            {
                Id = trails.Count == 0 ? 1 : trails.Max(t => t.Id) + 1,
                Name = dto.Name,
                Region = dto.Region,
                LengthKm = dto.LengthKm,
                IsCircular = dto.IsCircular
            };
            trails.Add(trail);
            return trail;
        }
    }
}
