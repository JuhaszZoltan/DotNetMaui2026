using TripPlanner.ViewModels;

namespace TripPlanner.Pages;

public partial class DestinationsPage : ContentPage
{
    DestinationsViewModel viewModel;

    public DestinationsPage(DestinationsViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Az oldal csak kéri a betöltést, a munkát a ViewModel végzi.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAsync();
    }

    int columns = 1;

    // Tisztán megjelenés, ezért maradhat az oldal kódjában: 340 egységenként egy oszlop.
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        int fitting = Math.Max(1, (int)(Width / 340));

        if (fitting == columns)
        {
            return;
        }

        columns = fitting;
        cardsLayout.Span = columns;
    }
}
