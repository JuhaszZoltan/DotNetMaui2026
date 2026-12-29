namespace Registration;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // Jövőbeli születési dátum nem választható.
        birthdayDatePicker.MaximumDate = DateTime.Today;
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        // Az első talált hiba marad meg: az else if ágak közül csak egy fut le.
        string error = "";

        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            error = "A név nem lehet üres.";
        }
        else if (emailEntry.Text == null || !emailEntry.Text.Contains('@'))
        {
            error = "Az e-mail-cím hibás.";
        }
        else if (passwordEntry.Text == null || passwordEntry.Text.Length < 8)
        {
            error = "A jelszó legalább 8 karakter legyen.";
        }
        else if (passwordEntry.Text != passwordAgainEntry.Text)
        {
            error = "A két jelszó nem egyezik.";
        }
        else if (!termsSwitch.IsToggled)
        {
            error = "A feltételeket el kell fogadni.";
        }

        if (error != "")
        {
            await DisplayAlertAsync("Hiányos adatok", error, "Rendben");
            return;
        }

        await DisplayAlertAsync("Kész", $"Üdv, {nameEntry.Text!.Trim()}!", "Rendben");
    }
}
