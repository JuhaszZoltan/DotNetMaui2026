namespace CounterMvvm;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // Az oldal egyetlen dolga: megmondja, melyik ViewModelhez tartozik.
        BindingContext = new CounterViewModel();
    }
}
