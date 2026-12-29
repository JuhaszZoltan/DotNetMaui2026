using TripPlanner.ViewModels;

namespace TripPlanner.Pages;

public partial class DestinationDetailsPage : ContentPage
{
    public DestinationDetailsPage(DestinationDetailsViewModel viewModel)
    {
        InitializeComponent();

        // A ViewModelt a rendszer hozza létre, és a konstruktorban adja át.
        BindingContext = viewModel;
    }
}
