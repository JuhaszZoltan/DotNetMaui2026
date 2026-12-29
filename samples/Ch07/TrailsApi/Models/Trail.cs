namespace TrailsApi.Models;

public class Trail
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public double LengthKm { get; set; }
    public bool IsCircular { get; set; }
}
