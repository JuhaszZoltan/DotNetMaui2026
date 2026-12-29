using System.Collections.ObjectModel;

namespace ShoppingList;

public partial class MainPage : ContentPage
{
    // A beállítás kulcsa állandó, hogy az írás és az olvasás biztosan ugyanazt használja.
    const string LastItemKey = "last_item";

    // Az app saját mappája: ide szabad írni, és az app eltávolításakor a tartalma is törlődik.
    string filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping.txt");

    // Szól a felületnek, ha elem kerül bele vagy törlődik belőle, ezért a lista magától frissül.
    ObservableCollection<string> items = new();

    public MainPage()
    {
        InitializeComponent();
        itemsCollectionView.ItemsSource = items;

        LoadItems();
        itemEntry.Placeholder = Preferences.Get(LastItemKey, "mit vegyünk?");
    }

    private void LoadItems()
    {
        // Az első indításkor még nincs fájl.
        if (!File.Exists(filePath))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(filePath))
        {
            items.Add(line);
        }

        UpdateCount();
    }

    private void SaveItems()
    {
        File.WriteAllLines(filePath, items);
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        string item = itemEntry.Text?.Trim() ?? "";

        if (item == "")
        {
            return;
        }

        if (items.Contains(item))
        {
            await DisplayAlertAsync("Már szerepel", $"A listán már van: {item}", "Rendben");
            return;
        }

        items.Add(item);
        SaveItems();
        Preferences.Set(LastItemKey, $"legutóbb: {item}");
        itemEntry.Text = "";
        UpdateCount();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        // Ha nincs kijelölt elem, a SelectedItem értéke null.
        string? selected = (string?)itemsCollectionView.SelectedItem;

        if (selected == null)
        {
            await DisplayAlertAsync("Nincs kijelölés", "Előbb koppints egy elemre!", "Rendben");
            return;
        }

        items.Remove(selected);
        // Enélkül a SelectedItem a már törölt tételre mutatna.
        itemsCollectionView.SelectedItem = null;
        SaveItems();
        UpdateCount();
    }

    private void UpdateCount()
    {
        if (items.Count == 0)
        {
            countLabel.Text = "A lista üres.";
        }
        else
        {
            countLabel.Text = $"{items.Count} tétel";
        }
    }
}
