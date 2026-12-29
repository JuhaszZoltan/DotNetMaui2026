namespace Login;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        // Ha a Text null, a ?. nem hívja meg a Trim() metódust, a ?? pedig üres szöveget ad
        // helyette.
        string email = emailEntry.Text?.Trim() ?? "";
        string password = passwordEntry.Text ?? "";

        if (!email.Contains('@'))
        {
            messageLabel.Text = "Az e-mail-címben nincs @ jel.";
            messageLabel.TextColor = Colors.Red;
            return;
        }

        if (password.Length < 8)
        {
            messageLabel.Text = "A jelszó túl rövid.";
            messageLabel.TextColor = Colors.Red;
            return;
        }

        // Ide csak hibátlan adatokkal jut el a kód: a hibás ágak return utasítással kiléptek.
        messageLabel.Text = "";
        await DisplayAlertAsync("Sikeres belépés", $"Üdv, {email}!", "Rendben");
    }
}
