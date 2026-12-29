namespace Tip;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Két esemény, de a teendő ugyanaz: mindkettő újraszámol.
    private void OnBillTextChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateResult();
    }

    private void OnPercentValueChanged(object? sender, ValueChangedEventArgs e)
    {
        UpdateResult();
    }

    private void UpdateResult()
    {
        // A csúszka értéke double, ezért kerekíteni kell.
        int percent = (int)Math.Round(percentSlider.Value);
        percentLabel.Text = $"Borravaló: {percent}%";

        // A TryParse hibás vagy üres szövegnél false értéket ad, kivétel nélkül.
        if (int.TryParse(billEntry.Text, out int bill) && bill > 0)
        {
            // Egész számokkal előbb szorzunk, aztán osztunk: a percent / 100 mindig 0 volna.
            int tip = bill * percent / 100;
            tipLabel.Text = $"Borravaló: {tip} Ft";
            totalLabel.Text = $"Fizetendő: {bill + tip} Ft";
        }
        else
        {
            tipLabel.Text = "Borravaló: –";
            totalLabel.Text = "Fizetendő: –";
        }
    }
}
