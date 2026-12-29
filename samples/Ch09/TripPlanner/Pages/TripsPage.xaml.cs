using TripPlanner.ViewModels;

namespace TripPlanner.Pages;

public partial class TripsPage : ContentPage
{
    TripsViewModel viewModel;

    public TripsPage(TripsViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Az összegzés minden megjelenéskor frissül: közben új terv kerülhetett a listába.
        viewModel.Refresh();
    }
}
