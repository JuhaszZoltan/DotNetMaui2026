namespace Todo;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // Az oldal kötéseinek forrása.
        BindingContext = new TodoViewModel();
    }
}
