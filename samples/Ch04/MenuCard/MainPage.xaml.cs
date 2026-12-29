namespace MenuCard;

public partial class MainPage : ContentPage
{
    // A kategóriaszűrő első eleme: nem szűr.
    const string AllCategories = "Minden";

    // Az összes étel. A szűrés ebből készít új listát, ezt magát nem változtatja meg.
    List<Dish> dishes = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    // Az oldal minden megjelenésekor lefut, a fájlt viszont elég egyszer beolvasni.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (dishes.Count == 0)
        {
            await LoadDishesAsync();

            List<string> categories = dishes
                .Select(d => d.Category)
                .Distinct()
                .ToList();
            categories.Insert(0, AllCategories);

            categoryPicker.ItemsSource = categories;
            // Kiváltja a SelectedIndexChanged eseményt, így az első szűrés magától lefut.
            categoryPicker.SelectedIndex = 0;
        }
    }

    private void ApplyFilter()
    {
        string text = searchBar.Text?.Trim() ?? "";
        string category = (string?)categoryPicker.SelectedItem ?? AllCategories;

        // OrdinalIgnoreCase: a kis- és nagybetű egyforma, és a magyar kettős betűk (sz, gy) sem
        // zavarják a keresést.
        List<Dish> result = dishes
            .Where(d => d.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(d => category == AllCategories || d.Category == category)
            .Where(d => !vegetarianSwitch.IsToggled || d.IsVegetarian)
            .OrderBy(d => d.Price)
            .ThenBy(d => d.Name)
            .ToList();

        dishesCollectionView.ItemsSource = result;
        countLabel.Text = $"Találat: {result.Count} / {dishes.Count}";
    }

    private async void OnDishesSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // A kijelölés megszüntetése is kiváltja ezt az eseményt: ilyenkor null az elem.
        Dish? dish = (Dish?)dishesCollectionView.SelectedItem;

        if (dish == null)
        {
            return;
        }

        string note = dish.IsVegetarian ? "Húsmentes étel." : "Húst tartalmaz.";
        await DisplayAlertAsync(dish.Name, $"{dish.Price} Ft\n{note}", "Rendben");

        dishesCollectionView.SelectedItem = null;
    }

    private async Task LoadDishesAsync()
    {
        // Az app csomagjába zárt fájl (Resources\Raw) csak olvasható, és csak aszinkron nyitható
        // meg.
        using Stream stream = await FileSystem.OpenAppPackageFileAsync("dishes.csv");
        using StreamReader reader = new(stream);

        string text = await reader.ReadToEndAsync();
        string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines.Skip(1))    // az első sor a fejléc
        {
            // A Trim() a Windowson mentett fájl sorvégi \r karakterét is levágja.
            string[] parts = line.Trim().Split(',');

            dishes.Add(new Dish
            {
                Name = parts[0],
                Category = parts[1],
                Price = int.Parse(parts[2]),
                IsVegetarian = bool.Parse(parts[3]),
            });
        }
    }
}
