using Knjiznica_MAUI.ViewModels;

namespace Knjiznica_MAUI.Pages;

public partial class KnjigePage : ContentPage
{
    private readonly KnjigeViewModel _viewModel;

    public KnjigePage(KnjigeViewModel viewModel)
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

    private void OnBookTapped(object sender, EventArgs e)
    {
        // Handler for book selection events
        if (sender is View view && view.BindingContext is Models.Knjiga knjiga)
        {
            // Možnost za dodajanje custom logike ob kliku na knjigo
            DisplayAlert("Info", $"Izbrana knjiga: {knjiga.Naslov} - {knjiga.AvtorIme}", "V redu");
        }
    }

    private async void OnISBNValidation(object sender, TextChangedEventArgs e)
    {
        // Custom ISBN validation logic
        if (sender is Entry entry)
        {
            var isbn = e.NewTextValue;
            if (!string.IsNullOrEmpty(isbn) && isbn.Length == 13)
            {
                // Simple ISBN format validation
                if (!isbn.StartsWith("978-"))
                {
                    entry.TextColor = Colors.Red;
                    await DisplayAlert("Napaka", "ISBN mora zaèeti z '978-'", "V redu");
                }
                else
                {
                    entry.TextColor = Colors.Green;
                }
            }
        }
    }
}