using Knjiznica_MAUI.ViewModels;

namespace Knjiznica_MAUI.Pages;

public partial class KategorijePage : ContentPage
{
    private readonly KategorijeViewModel _viewModel;

    public KategorijePage(KategorijeViewModel viewModel)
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

    private void OnCategoryTapped(object sender, EventArgs e)
    {
        // Handler for category selection events
        if (sender is View view && view.BindingContext is Models.Kategorija kategorija)
        {
            // Možnost za dodajanje custom logike ob kliku na kategorijo
            DisplayAlert("Info", $"Izbrana kategorija: {kategorija.Ime}", "V redu");
        }
    }
}