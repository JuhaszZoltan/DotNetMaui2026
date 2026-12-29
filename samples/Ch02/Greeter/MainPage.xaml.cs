namespace Greeter;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // async: a metódusban await áll, mert a felugró üzenetre várni kell.
    private async void OnGreetClicked(object? sender, EventArgs e)
    {
        // Amíg a felhasználó nem írt semmit, a Text null is lehet. Ez a null, az üres és a csupa
        // szóköz esetet egyszerre kezeli.
        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlertAsync("Hiányzó adat", "Írd be a neved!", "Rendben");
            return;
        }

        // A Trim() levágja a név elejéről és végéről a szóközöket.
        greetingLabel.Text = $"Szia, {nameEntry.Text.Trim()}!";
    }

    private async void OnClearClicked(object? sender, EventArgs e)
    {
        // Négy szöveggel kérdés lesz belőle: az első gomb true, a második false.
        bool confirmed = await DisplayAlertAsync(
            "Törlés", "Biztosan törlöd a nevet?", "Igen", "Nem");

        if (confirmed)
        {
            nameEntry.Text = "";
            greetingLabel.Text = "";
        }
    }
}
