using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using Knjiznica_MAUI.Models;
using Knjiznica_MAUI.Services;
using static Android.Icu.Text.CaseMap;

namespace Knjiznica_MAUI.ViewModels
{
    public class KategorijeViewModel : BaseViewModel
    {
        private ObservableCollection<Kategorija> _kategorije = new();
        private ObservableCollection<Kategorija> _filteredKategorije = new();
        private Kategorija? _selectedKategorija;
        private string _searchText = string.Empty;
        private bool _isAddingOrEditing;
        private string _sortBy = "Ime";
        private bool _sortAscending = true;

        public KategorijeViewModel(ApiService apiService) : base(apiService)
        {
            Title = "Kategorije";

            LoadKategorijeCommand = new Command(async () => await LoadKategorijeAsync());
            AddKategorijaCommand = new Command(async () => await AddKategorijaAsync());
            EditKategorijaCommand = new Command<Kategorija>(async (kategorija) => await EditKategorijaAsync(kategorija));
            DeleteKategorijaCommand = new Command<Kategorija>(async (kategorija) => await DeleteKategorijaAsync(kategorija));
            SaveKategorijaCommand = new Command(async () => await SaveKategorijaAsync());
            CancelCommand = new Command(() => CancelEdit());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SortCommand = new Command<string>(async (sortBy) => await SortKategorijeAsync(sortBy));
        }

        // Properties
        public ObservableCollection<Kategorija> Kategorije
        {
            get => _kategorije;
            set => SetProperty(ref _kategorije, value);
        }

        public ObservableCollection<Kategorija> FilteredKategorije
        {
            get => _filteredKategorije;
            set => SetProperty(ref _filteredKategorije, value);
        }

        public Kategorija? SelectedKategorija
        {
            get => _selectedKategorija;
            set => SetProperty(ref _selectedKategorija, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    _ = FilterKategorijeAsync();
                }
            }
        }

        public bool IsAddingOrEditing
        {
            get => _isAddingOrEditing;
            set => SetProperty(ref _isAddingOrEditing, value);
        }

        public string SortBy
        {
            get => _sortBy;
            set => SetProperty(ref _sortBy, value);
        }

        public bool SortAscending
        {
            get => _sortAscending;
            set => SetProperty(ref _sortAscending, value);
        }

        // Commands
        public ICommand LoadKategorijeCommand { get; }
        public ICommand AddKategorijaCommand { get; }
        public ICommand EditKategorijaCommand { get; }
        public ICommand DeleteKategorijaCommand { get; }
        public ICommand SaveKategorijaCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SortCommand { get; }

        public override async void OnAppearing()
        {
            base.OnAppearing();
            if (!Kategorije.Any())
            {
                await LoadKategorijeAsync();
            }
        }

        private async Task LoadKategorijeAsync()
        {
            await ExecuteAsync(async () =>
            {
                var kategorije = await _apiService.GetKategorijeAsync();

                Kategorije.Clear();
                foreach (var kategorija in kategorije)
                {
                    Kategorije.Add(kategorija);
                }

                await SortKategorijeAsync(SortBy);
            });
        }

        private async Task FilterKategorijeAsync()
        {
            await Task.Run(() =>
            {
                var filtered = string.IsNullOrWhiteSpace(SearchText)
                    ? Kategorije.ToList()
                    : Kategorije.Where(k => k.SearchText.Contains(SearchText.ToLowerInvariant())).ToList();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    FilteredKategorije.Clear();
                    foreach (var kategorija in filtered)
                    {
                        FilteredKategorije.Add(kategorija);
                    }
                });
            });
        }

        private async Task SortKategorijeAsync(string sortBy)
        {
            if (string.IsNullOrEmpty(sortBy))
                return;

            await Task.Run(() =>
            {
                var sourceList = string.IsNullOrWhiteSpace(SearchText) ? Kategorije : FilteredKategorije;
                var sortedList = sortBy switch
                {
                    "Ime" => SortAscending
                        ? sourceList.OrderBy(k => k.Ime).ToList()
                        : sourceList.OrderByDescending(k => k.Ime).ToList(),
                    "SteviloKnjig" => SortAscending
                        ? sourceList.OrderBy(k => k.SteviloKnjig).ToList()
                        : sourceList.OrderByDescending(k => k.SteviloKnjig).ToList(),
                    _ => sourceList.ToList()
                };

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (string.IsNullOrWhiteSpace(SearchText))
                    {
                        Kategorije.Clear();
                        foreach (var kategorija in sortedList)
                        {
                            Kategorije.Add(kategorija);
                        }
                    }
                    else
                    {
                        FilteredKategorije.Clear();
                        foreach (var kategorija in sortedList)
                        {
                            FilteredKategorije.Add(kategorija);
                        }
                    }
                });
            });

            SortBy = sortBy;
            SortAscending = !SortAscending;
        }

        private async Task AddKategorijaAsync()
        {
            SelectedKategorija = new Kategorija();
            IsAddingOrEditing = true;
        }

        private async Task EditKategorijaAsync(Kategorija kategorija)
        {
            if (kategorija == null) return;

            SelectedKategorija = new Kategorija
            {
                Id = kategorija.Id,
                Ime = kategorija.Ime,
                Opis = kategorija.Opis
            };
            IsAddingOrEditing = true;
        }

        private async Task DeleteKategorijaAsync(Kategorija kategorija)
        {
            if (kategorija == null) return;

            var confirm = await ShowConfirmationAsync(
                "Potrditev brisanja",
                $"Ali res želite izbrisati kategorijo '{kategorija.Ime}'?");

            if (!confirm) return;

            await ExecuteAsync(async () =>
            {
                var success = await _apiService.DeleteKategorijaAsync(kategorija.Id);
                if (success)
                {
                    Kategorije.Remove(kategorija);
                    if (FilteredKategorije.Contains(kategorija))
                        FilteredKategorije.Remove(kategorija);

                    await ShowSuccessAsync("Kategorija je bila uspešno izbrisana.");
                }
                else
                {
                    throw new Exception("Brisanje kategorije ni uspelo.");
                }
            });
        }

        private async Task SaveKategorijaAsync()
        {
            if (SelectedKategorija == null) return;

            // Validacija
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(SelectedKategorija);
            var isValid = Validator.TryValidateObject(SelectedKategorija, validationContext, validationResults, true);

            if (!isValid)
            {
                var errors = string.Join("\n", validationResults.Select(vr => vr.ErrorMessage));
                await ShowErrorAsync($"Prosimo, popravite naslednje napake:\n{errors}");
                return;
            }

            await ExecuteAsync(async () =>
            {
                if (SelectedKategorija.Id == 0)
                {
                    // Dodaj novo kategorijo
                    var newKategorija = await _apiService.CreateKategorijaAsync(SelectedKategorija);
                    Kategorije.Add(newKategorija);
                    await ShowSuccessAsync("Kategorija je bila uspešno dodana.");
                }
                else
                {
                    // Posodobi obstojeèo kategorijo
                    var updatedKategorija = await _apiService.UpdateKategorijaAsync(SelectedKategorija.Id, SelectedKategorija);

                    var existingKategorija = Kategorije.FirstOrDefault(k => k.Id == updatedKategorija.Id);
                    if (existingKategorija != null)
                    {
                        var index = Kategorije.IndexOf(existingKategorija);
                        Kategorije[index] = updatedKategorija;
                    }

                    await ShowSuccessAsync("Kategorija je bila uspešno posodobljena.");
                }

                IsAddingOrEditing = false;
                SelectedKategorija = null;
                await FilterKategorijeAsync();
            });
        }

        private void CancelEdit()
        {
            IsAddingOrEditing = false;
            SelectedKategorija = null;
        }

        private async Task RefreshAsync()
        {
            await LoadKategorijeAsync();
        }
    }
}