namespace TripPlanner.Models;

// Egy úti cél: a destinations.json egy eleme.
public class Destination
{
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public int Elevation { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = "";

    public string Info => $"{Region} · {Elevation} m";
}
