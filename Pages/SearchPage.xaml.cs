using Knjiznica_MAUI.ViewModels;
using Knjiznica_MAUI.Models;

namespace Knjiznica_MAUI.Pages;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel _viewModel;

    public SearchPage(SearchViewModel viewModel)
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

    private async void OnResultTapped(object sender, EventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext != null)
        {
            var item = frame.BindingContext;
            string message = "";
            string title = "Podrobnosti";

            switch (item)
            {
                case Avtor avtor:
                    title = "Avtor";
                    message = $"Ime: {avtor.PolnoIme}\n" +
                             $"Email: {avtor.Email}\n" +
                             $"Datum rojstva: {avtor.FormatiranDatumRojstva}\n" +
                             $"Biografija: {avtor.Biografija ?? "Ni na voljo"}";
                    break;

                case Kategorija kategorija:
                    title = "Kategorija";
                    message = $"Ime: {kategorija.Ime}\n" +
                             $"Opis: {kategorija.Opis ?? "Ni na voljo"}\n" +
                             $"Število knjig: {kategorija.SteviloKnjig}";
                    break;

                case Knjiga knjiga:
                    title = "Knjiga";
                    message = $"Naslov: {knjiga.Naslov}\n" +
                             $"Avtor: {knjiga.AvtorIme}\n" +
                             $"Kategorija: {knjiga.KategorijaIme}\n" +
                             $"ISBN: {knjiga.ISBN}\n" +
                             $"Datum izdaje: {knjiga.FormatiranDatumIzdaje}";
                    break;

                default:
                    message = "Podrobnosti niso na voljo";
                    break;
            }

            await DisplayAlert(title, message, "V redu");
        }
    }

    private void OnQuickSearchClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            switch (button.Text)
            {
                case "👤 Avtorji":
                    _viewModel.SelectedSearchType = "Avtorji";
                    break;
                case "📁 Kategorije":
                    _viewModel.SelectedSearchType = "Kategorije";
                    break;
                case "📖 Knjige":
                    _viewModel.SelectedSearchType = "Knjige";
                    break;
            }
        }
    }

    private void OnSearchEntryCompleted(object sender, EventArgs e)
    {
        // Handler za když user pritisne Enter v iskalni vrstici
        if (_viewModel.SearchCommand.CanExecute(null))
        {
            _viewModel.SearchCommand.Execute(null);
        }
    }

    private void OnSearchEntryFocused(object sender, FocusEventArgs e)
    {
        // Handler za focus events
        if (e.IsFocused && sender is Entry entry)
        {
            // Možnost za dodajanje custom logike ob fokusu
            entry.BackgroundColor = Colors.LightYellow;
        }
        else if (sender is Entry entry2)
        {
            entry2.BackgroundColor = Colors.White;
        }
    }
}