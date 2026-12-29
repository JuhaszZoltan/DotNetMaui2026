namespace Counter;

public partial class MainPage : ContentPage
{
    // A számláló értéke. Mező, nem helyi változó: két koppintás között is meg kell maradnia.
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    // A felső gomb eseménykezelője. A sender és az e paraméter most nem kell, de a formája
    // kötött.
    private void OnCountClicked(object? sender, EventArgs e)
    {
        count++;
        // A Text szöveg, ezért a számot át kell alakítani.
        countLabel.Text = count.ToString();
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        count = 0;
        countLabel.Text = "0";
    }
}
