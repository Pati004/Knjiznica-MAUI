using Knjiznica_MAUI.ViewModels;

namespace Knjiznica_MAUI.Pages;

public partial class AvtorjiPage : ContentPage
{
    private readonly AvtorjiViewModel _viewModel;

    public AvtorjiPage(AvtorjiViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.OnDisappearing();
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        // Dodatno custom iskanje logiko lahko dodamo tukaj
        // ViewModel že handla SearchText property changes
    }

    private async void OnRefreshRequested(object sender, EventArgs e)
    {
        // Pull-to-refresh funkcionalnost
        if (sender is RefreshView refreshView)
        {
            await Task.Delay(1000); // Simulate delay
            refreshView.IsRefreshing = false;
        }
    }
}