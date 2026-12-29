namespace FuelCost;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // Innen veszik az értéküket az oldal kötései.
        BindingContext = new FuelViewModel();
    }
}
