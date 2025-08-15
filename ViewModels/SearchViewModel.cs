using System.Collections.ObjectModel;
using System.Windows.Input;
using Knjiznica_MAUI.Models;
using Knjiznica_MAUI.Services;
using static Android.Icu.Text.CaseMap;

namespace Knjiznica_MAUI.ViewModels
{
    public class SearchViewModel : BaseViewModel
    {
        private string _searchText = string.Empty;
        private string _selectedSearchType = "Vse";
        private ObservableCollection<object> _searchResults = new();
        private bool _hasSearched;

        public SearchViewModel(ApiService apiService) : base(apiService)
        {
            Title = "Iskanje";

            SearchCommand = new Command(async () => await PerformSearchAsync());
            ClearCommand = new Command(() => ClearSearch());

            SearchTypes = new ObservableCollection<string>
            {
                "Vse",
                "Avtorji",
                "Kategorije",
                "Knjige"
            };
        }

        // Properties
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public string SelectedSearchType
        {
            get => _selectedSearchType;
            set => SetProperty(ref _selectedSearchType, value);
        }

        public ObservableCollection<object> SearchResults
        {
            get => _searchResults;
            set => SetProperty(ref _searchResults, value);
        }

        public ObservableCollection<string> SearchTypes { get; }

        public bool HasSearched
        {
            get => _hasSearched;
            set => SetProperty(ref _hasSearched, value);
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand ClearCommand { get; }

        private async Task PerformSearchAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await ShowErrorAsync("Prosimo, vnesite iskalni izraz.");
                return;
            }

            await ExecuteAsync(async () =>
            {
                var results = new List<object>();

                switch (SelectedSearchType)
                {
                    case "Avtorji":
                        var avtorji = await _apiService.GetAvtorjiAsync(SearchText);
                        results.AddRange(avtorji);
                        break;

                    case "Kategorije":
                        var kategorije = await _apiService.GetKategorijeAsync(SearchText);
                        results.AddRange(kategorije);
                        break;

                    case "Knjige":
                        var knjige = await _apiService.GetKnjigeAsync(SearchText);
                        // Dodamo navigation properties
                        var avtorjiAll = await _apiService.GetAvtorjiAsync();
                        var kategorijeAll = await _apiService.GetKategorijeAsync();

                        foreach (var knjiga in knjige)
                        {
                            knjiga.Avtor = avtorjiAll.FirstOrDefault(a => a.Id == knjiga.AvtorId);
                            knjiga.Kategorija = kategorijeAll.FirstOrDefault(k => k.Id == knjiga.KategorijaId);
                        }
                        results.AddRange(knjige);
                        break;

                    case "Vse":
                    default:
                        // Iskanje po vseh entitetah
                        var searchTasks = new[]
                        {
                            _apiService.GetAvtorjiAsync(SearchText),
                            _apiService.GetKategorijeAsync(SearchText),
                            _apiService.GetKnjigeAsync(SearchText)
                        };

                        await Task.WhenAll(searchTasks);

                        var avtorjiResults = await searchTasks[0];
                        var kategorijeResults = await searchTasks[1];
                        var knjigeResults = await searchTasks[2];

                        // Dodamo navigation properties za knjige
                        var avtorjiForBooks = await _apiService.GetAvtorjiAsync();
                        var kategorijeForBooks = await _apiService.GetKategorijeAsync();

                        foreach (var knjiga in knjigeResults)
                        {
                            knjiga.Avtor = avtorjiForBooks.FirstOrDefault(a => a.Id == knjiga.AvtorId);
                            knjiga.Kategorija = kategorijeForBooks.FirstOrDefault(k => k.Id == knjiga.KategorijaId);
                        }

                        results.AddRange(avtorjiResults);
                        results.AddRange(kategorijeResults);
                        results.AddRange(knjigeResults);
                        break;
                }

                SearchResults.Clear();
                foreach (var result in results)
                {
                    SearchResults.Add(result);
                }

                HasSearched = true;

                if (!results.Any())
                {
                    await ShowSuccessAsync($"Ni najdenih rezultatov za '{SearchText}'.");
                }
            });
        }

        private void ClearSearch()
        {
            SearchText = string.Empty;
            SearchResults.Clear();
            HasSearched = false;
            SelectedSearchType = "Vse";
        }

        public string GetItemDisplayText(object item)
        {
            return item switch
            {
                Avtor avtor => $"👤 {avtor.PolnoIme} ({avtor.Email})",
                Kategorija kategorija => $"📁 {kategorija.Ime}",
                Knjiga knjiga => $"📖 {knjiga.Naslov} - {knjiga.AvtorIme}",
                _ => item?.ToString() ?? string.Empty
            };
        }

        public string GetItemSubtitle(object item)
        {
            return item switch
            {
                Avtor avtor => $"Rojen: {avtor.FormatiranDatumRojstva}",
                Kategorija kategorija => kategorija.Opis ?? "Brez opisa",
                Knjiga knjiga => $"Kategorija: {knjiga.KategorijaIme} | Izdano: {knjiga.FormatiranDatumIzdaje}",
                _ => string.Empty
            };
        }

        public Color GetItemColor(object item)
        {
            return item switch
            {
                Avtor => Colors.LightBlue,
                Kategorija => Colors.LightGreen,
                Knjiga => Colors.LightCoral,
                _ => Colors.LightGray
            };
        }
    }
}