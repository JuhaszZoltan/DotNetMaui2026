namespace PizzaOrder;

public partial class MainPage : ContentPage
{
    // Az árak egy helyen állnak: ha változnak, csak itt kell átírni.
    const int CheesePrice = 400;
    const int DeliveryPrice = 600;

    // Két párhuzamos tömb: az azonos sorszámú név és ár összetartozik.
    string[] sizeNames = { "Kicsi (26 cm)", "Normál (32 cm)", "Családi (45 cm)" };
    int[] sizePrices = { 2400, 3200, 5900 };

    public MainPage()
    {
        InitializeComponent();

        sizePicker.ItemsSource = sizeNames;
    }

    // Az EventArgs minden esemény adatának közös őse, ezért jó ez a metódus mind a négyhez.
    private void OnOrderChanged(object? sender, EventArgs e)
    {
        UpdateTotal();
    }

    private int CalculateTotal()
    {
        int count = (int)countStepper.Value;
        int price = sizePrices[sizePicker.SelectedIndex];

        if (cheeseCheckBox.IsChecked)
        {
            price += CheesePrice;
        }

        // A feltét darabonként számít, a kiszállítás rendelésenként egyszer.
        int total = price * count;

        if (deliverySwitch.IsToggled)
        {
            total += DeliveryPrice;
        }

        return total;
    }

    private void UpdateTotal()
    {
        countLabel.Text = $"{(int)countStepper.Value} db";

        // A -1 jelentése: még nincs választott elem. Ilyenkor a tömböt nem szabad indexelni.
        if (sizePicker.SelectedIndex == -1)
        {
            totalLabel.Text = "Válassz méretet!";
            orderButton.IsEnabled = false;
            return;
        }

        totalLabel.Text = $"Fizetendő: {CalculateTotal()} Ft";
        orderButton.IsEnabled = true;
    }

    private async void OnOrderClicked(object? sender, EventArgs e)
    {
        string size = sizeNames[sizePicker.SelectedIndex];
        int count = (int)countStepper.Value;

        await DisplayAlertAsync(
            "Köszönjük a rendelést!",
            $"{count} db {size} pizza, összesen {CalculateTotal()} Ft.",
            "Rendben");
    }
}
