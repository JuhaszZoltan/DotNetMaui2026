using System.ComponentModel;
using System.Windows.Input;

namespace CounterMvvm;

// A számláló képernyő nélkül is használható: nem ismeri az oldalt.
public class CounterViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    int count = 0;

    public int Count
    {
        get { return count; }
        set
        {
            count = value;
            OnPropertyChanged(nameof(Count));
            // Szól a nullázó parancsnak: nézze meg újra, végrehajtható-e. A gomb ettől tilt le
            // vagy enged.
            resetCommand.ChangeCanExecute();
        }
    }

    // Command típusú mező is kell, mert a ChangeCanExecute() az ICommand interfészben nincs
    // benne.
    Command resetCommand;

    public ICommand AddCommand { get; }
    public ICommand ResetCommand { get { return resetCommand; } }

    public CounterViewModel()
    {
        // A XAML CommandParameter értéke szövegként érkezik a metódusba.
        AddCommand = new Command<string>(Add);
        // A második metódus mondja meg, végrehajtható-e a parancs.
        resetCommand = new Command(Reset, CanReset);
    }

    private void Add(string step)
    {
        Count += int.Parse(step);
    }

    private void Reset()
    {
        Count = 0;
    }

    private bool CanReset()
    {
        return Count != 0;
    }
}
