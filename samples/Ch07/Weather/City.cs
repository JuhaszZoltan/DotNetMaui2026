namespace Weather;

// Egy város és a koordinátái.
public class City
{
    public string Name { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    // A Picker ezt írja ki a listájában.
    public override string ToString()
    {
        return Name;
    }
}
