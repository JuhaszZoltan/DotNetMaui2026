namespace Hello;

// Az oldal C# fele (code-behind). A partial azt jelzi, hogy az osztály másik fele a XAML-ből
// készül.
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        // Ez a hívás építi fel a képernyőt a XAML alapján, ezért mindig ez az első sor.
        InitializeComponent();
    }
}
