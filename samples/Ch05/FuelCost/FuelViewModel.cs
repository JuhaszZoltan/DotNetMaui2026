using System.ComponentModel;

namespace FuelCost;

// A képernyő állapota külön osztályban. Az INotifyPropertyChanged szerződés szerint szól, ha egy
// tulajdonsága megváltozott.
public class FuelViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // A ?. miatt csak akkor vált ki eseményt, ha van feliratkozó.
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    double distance = 100;

    public double Distance
    {
        get { return distance; }
        set
        {
            // Tízesre kerekít. A kétirányú kötés a kerekített értéket a csúszkának is
            // visszaadja.
            distance = Math.Round(value / 10) * 10;
            OnPropertyChanged(nameof(Distance));
            OnPropertyChanged(nameof(Cost));
        }
    }

    double consumption = 6.5;

    public double Consumption
    {
        get { return consumption; }
        set
        {
            consumption = Math.Round(value, 1);
            OnPropertyChanged(nameof(Consumption));
            OnPropertyChanged(nameof(Cost));
        }
    }

    double pricePerLiter = 600;

    public double PricePerLiter
    {
        get { return pricePerLiter; }
        set
        {
            pricePerLiter = Math.Round(value);
            OnPropertyChanged(nameof(PricePerLiter));
            OnPropertyChanged(nameof(Cost));
        }
    }

    public double Cost
    {
        // Számított, csak olvasható érték. Magától nem szól: a három set ág jelzi, hogy
        // megváltozott.
        get { return distance / 100 * consumption * pricePerLiter; }
    }
}
