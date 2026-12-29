namespace SlowButton;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;
        counterButton.Text = $"Koppintások: {count}";
    }

    private void OnBlockingClicked(object? sender, EventArgs e)
    {
        statusLabel.Text = "Dolgozom…";
        workingIndicator.IsRunning = true;

        // ROSSZ minta: megállítja a felület szálát. Öt másodpercig semmi nem rajzolódik, és a
        // koppintásokra sem válaszol az app.
        Thread.Sleep(5000);

        workingIndicator.IsRunning = false;
        statusLabel.Text = "Kész (rosszul).";
    }

    private async void OnAsyncClicked(object? sender, EventArgs e)
    {
        statusLabel.Text = "Dolgozom…";
        workingIndicator.IsRunning = true;

        // JÓ minta: a metódus itt felfüggesztődik, a felület szála közben szabad.
        await Task.Delay(5000);

        workingIndicator.IsRunning = false;
        statusLabel.Text = "Kész (jól).";
    }
}
