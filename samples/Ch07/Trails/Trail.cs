namespace Trails;

// Egy túra. A nevek csak a kezdőbetűben térnek el a JSON mezőitől, ezért nem kell attribútum.
public class Trail
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public double LengthKm { get; set; }
    public bool IsCircular { get; set; }

    public string Info => IsCircular
        ? $"{Region} · {LengthKm} km · körtúra"
        : $"{Region} · {LengthKm} km";
}
