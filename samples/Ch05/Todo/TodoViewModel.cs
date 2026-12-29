using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace Todo;

public class TodoViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // A lista ehhez van kötve; a hozzáadást és a törlést magától követi.
    public ObservableCollection<TodoItem> Items { get; } = new();

    string newTitle = "";

    public string NewTitle
    {
        get { return newTitle; }
        set
        {
            newTitle = value;
            OnPropertyChanged(nameof(NewTitle));
        }
    }

    public string Summary
    {
        // Számított szöveg: az Add() és a RemoveDone() szól, ha megváltozott.
        get { return Items.Count == 0 ? "Nincs teendő." : $"{Items.Count} teendő"; }
    }

    public ICommand AddCommand { get; }
    public ICommand RemoveDoneCommand { get; }

    public TodoViewModel()
    {
        AddCommand = new Command(Add);
        RemoveDoneCommand = new Command(RemoveDone);
    }

    private void Add()
    {
        string title = NewTitle.Trim();

        if (title == "")
        {
            return;
        }

        Items.Add(new TodoItem { Title = title });
        // A kétirányú kötés miatt ettől a beviteli mező is kiürül.
        NewTitle = "";
        OnPropertyChanged(nameof(Summary));
    }

    private void RemoveDone()
    {
        // Előbb összegyűjtjük, aztán törlünk: a bejárt gyűjteményből menet közben nem lehet
        // törölni.
        List<TodoItem> doneItems = Items.Where(i => i.IsDone).ToList();

        foreach (TodoItem item in doneItems)
        {
            Items.Remove(item);
        }

        OnPropertyChanged(nameof(Summary));
    }
}
