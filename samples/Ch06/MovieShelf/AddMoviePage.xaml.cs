namespace MovieShelf;

public partial class AddMoviePage : ContentPage
{
    public AddMoviePage()
    {
        InitializeComponent();

        // Zárt lista: a műfajt nem lehet elgépelni, így a statisztika sem esik szét.
        genrePicker.ItemsSource = new string[]
        {
            "akció", "animáció", "dráma", "sci-fi", "szatíra", "thriller", "vígjáték",
        };
    }

    private void OnRatingValueChanged(object? sender, ValueChangedEventArgs e)
    {
        ratingLabel.Text = $"Értékelés: {(int)Math.Round(ratingSlider.Value)}/10";
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        // Hibánál üzenünk és kilépünk; az űrlap nyitva marad, a beírt adatok megmaradnak.
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            await DisplayAlertAsync("Hiányzó adat", "A cím nem lehet üres.", "Rendben");
            return;
        }

        // Az out változó a feltétel második felében már használható.
        bool yearIsValid = int.TryParse(yearEntry.Text, out int year)
            && year >= 1900 && year <= DateTime.Today.Year;

        if (!yearIsValid)
        {
            await DisplayAlertAsync("Hibás adat", "Az évszám nem megfelelő.", "Rendben");
            return;
        }

        if (genrePicker.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Hiányzó adat", "Válassz műfajt!", "Rendben");
            return;
        }

        // A pontosvessző a fájlban mezőelválasztó, a sortörés pedig új filmet jelentene:
        // kicseréljük őket.
        MovieStore.Movies.Add(new Movie
        {
            Title = titleEntry.Text.Trim().Replace(';', ','),
            Year = year,
            Genre = (string)genrePicker.SelectedItem,
            Rating = (int)Math.Round(ratingSlider.Value),
            Note = (noteEditor.Text ?? "").Replace(';', ',').ReplaceLineEndings(" "),
        });
        MovieStore.Save();

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
