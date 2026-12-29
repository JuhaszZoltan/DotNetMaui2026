namespace Calculator;

public partial class MainPage : ContentPage
{
    // A kijelző mellett ez a három mező a számológép teljes állapota.
    long firstNumber = 0;
    string pendingOperator = "";
    bool startNewNumber = true;

    public MainPage()
    {
        InitializeComponent();
    }

    // A sender az a gomb, amelyre koppintottak; a felirata a számjegy.
    private void OnDigitClicked(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;

        // Új szám kezdődik, vagy csak egy 0 áll a kijelzőn: lecseréljük, különben hozzáfűzünk.
        if (startNewNumber || displayLabel.Text == "0")
        {
            displayLabel.Text = button.Text;
            startNewNumber = false;
        }
        else if (displayLabel.Text.Length < 9)
        {
            displayLabel.Text += button.Text;
        }
    }

    private void OnOperatorClicked(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;

        // A függőben lévő művelet előbb elkészül, így láncolható: 2 + 3 × 4.
        if (!startNewNumber)
        {
            Calculate();
        }

        // Ha a kijelzőn a Hiba szó áll, az eredmény 0, és az app nem áll le.
        long.TryParse(displayLabel.Text, out firstNumber);
        pendingOperator = button.Text;
        startNewNumber = true;
    }

    private void OnEqualsClicked(object? sender, EventArgs e)
    {
        Calculate();
        pendingOperator = "";
        startNewNumber = true;
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        firstNumber = 0;
        pendingOperator = "";
        startNewNumber = true;
        displayLabel.Text = "0";
    }

    private void Calculate()
    {
        if (pendingOperator == "")
        {
            return;
        }

        long.TryParse(displayLabel.Text, out long secondNumber);

        // Az egész számok nullával osztása kivételt dobna, ezért előbb megnézzük.
        if (pendingOperator == "÷" && secondNumber == 0)
        {
            displayLabel.Text = "Hiba";
            return;
        }

        long result = 0;
        switch (pendingOperator)
        {
            case "+": result = firstNumber + secondNumber; break;
            case "−": result = firstNumber - secondNumber; break;
            case "×": result = firstNumber * secondNumber; break;
            case "÷": result = firstNumber / secondNumber; break;
        }

        displayLabel.Text = result.ToString();
    }
}
