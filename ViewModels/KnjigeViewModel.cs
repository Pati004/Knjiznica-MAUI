using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using Knjiznica_MAUI.Models;
using Knjiznica_MAUI.Services;
using static Android.Icu.Text.CaseMap;

namespace Knjiznica_MAUI.ViewModels
{
    public class KnjigeViewModel : BaseViewModel
    {
        private ObservableCollection<Knjiga> _knjige = new();
        private ObservableCollection<Knjiga> _filteredKnjige = new();
        private ObservableCollection<Avtor> _avtorji = new();
        private ObservableCollection<Kategorija> _kategorije = new();

        private Knjiga? _selectedKnjiga;
        private Avtor? _selectedAvtor;
        private Kategorija? _selectedKategorija;

        private string _searchText = string.Empty;
        private bool _isAddingOrEditing;
        private string _sortBy = "Naslov";
        private bool _sortAscending = true;

        public KnjigeViewModel(ApiService apiService) : base(apiService)
        {
            Title = "Knjige";

            LoadKnjigeCommand = new Command(async () => await LoadKnjigeAsync());
            AddKnjigaCommand = new Command(async () => await AddKnjigaAsync());
            EditKnjigaCommand = new Command<Knjiga>(async (knjiga) => await EditKnjigaAsync(knjiga));
            DeleteKnjigaCommand = new Command<Knjiga>(async (knjiga) => await DeleteKnjigaAsync(knjiga));
            SaveKnjigaCommand = new Command(async () => await SaveKnjigaAsync());
            CancelCommand = new Command(() => CancelEdit());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SortCommand = new Command<string>(async (sortBy) => await SortKnjigeAsync(sortBy));
        }

        // Properties
        public ObservableCollection<Knjiga> Knjige
        {
            get => _knjige;
            set => SetProperty(ref _knjige, value);
        }

        public ObservableCollection<Knjiga> FilteredKnjige
        {
            get => _filteredKnjige;
            set => SetProperty(ref _filteredKnjige, value);
        }

        public ObservableCollection<Avtor> Avtorji
        {
            get => _avtorji;
            set => SetProperty(ref _avtorji, value);
        }

        public ObservableCollection<Kategorija> Kategorije
        {
            get => _kategorije;
            set => SetProperty(ref _kategorije, value);
        }

        public Knjiga? SelectedKnjiga
        {
            get => _selectedKnjiga;
            set => SetProperty(ref _selectedKnjiga, value);
        }

        public Avtor? SelectedAvtor
        {
            get => _selectedAvtor;
            set
            {
                if (SetProperty(ref _selectedAvtor, value) && SelectedKnjiga != null && value != null)
                {
                    SelectedKnjiga.AvtorId = value.Id;
                    SelectedKnjiga.Avtor = value;
                }
            }
        }

        public Kategorija? SelectedKategorija
        {
            get => _selectedKategorija;
            set
            {
                if (SetProperty(ref _selectedKategorija, value) && SelectedKnjiga != null && value != null)
                {
                    SelectedKnjiga.KategorijaId = value.Id;
                    SelectedKnjiga.Kategorija = value;
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    _ = FilterKnjigeAsync();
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
        public ICommand LoadKnjigeCommand { get; }
        public ICommand AddKnjigaCommand { get; }
        public ICommand EditKnjigaCommand { get; }
        public ICommand DeleteKnjigaCommand { get; }
        public ICommand SaveKnjigaCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SortCommand { get; }

        public override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadInitialDataAsync();
        }

        private async Task LoadInitialDataAsync()
        {
            await ExecuteAsync(async () =>
            {
                // Naložimo avtorje in kategorije najprej
                var avtorjiTask = _apiService.GetAvtorjiAsync();
                var kategorijeTask = _apiService.GetKategorijeAsync();

                await Task.WhenAll(avtorjiTask, kategorijeTask);

                var avtorji = await avtorjiTask;
                var kategorije = await kategorijeTask;

                Avtorji.Clear();
                foreach (var avtor in avtorji)
                {
                    Avtorji.Add(avtor);
                }

                Kategorije.Clear();
                foreach (var kategorija in kategorije)
                {
                    Kategorije.Add(kategorija);
                }

                // Nato naložimo knjige
                await LoadKnjigeAsync();
            });
        }

        private async Task LoadKnjigeAsync()
        {
            await ExecuteAsync(async () =>
            {
                var knjige = await _apiService.GetKnjigeAsync();

                Knjige.Clear();
                foreach (var knjiga in knjige)
                {
                    // Nastavimo navigation properties
                    knjiga.Avtor = Avtorji.FirstOrDefault(a => a.Id == knjiga.AvtorId);
                    knjiga.Kategorija = Kategorije.FirstOrDefault(k => k.Id == knjiga.KategorijaId);
                    Knjige.Add(knjiga);
                }

                await SortKnjigeAsync(SortBy);
            }, false); // Ne prikazuj loading, ker je že prikazan v LoadInitialDataAsync
        }

        private async Task FilterKnjigeAsync()
        {
            await Task.Run(() =>
            {
                var filtered = string.IsNullOrWhiteSpace(SearchText)
                    ? Knjige.ToList()
                    : Knjige.Where(k => k.SearchText.Contains(SearchText.ToLowerInvariant())).ToList();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    FilteredKnjige.Clear();
                    foreach (var knjiga in filtered)
                    {
                        FilteredKnjige.Add(knjiga);
                    }
                });
            });
        }

        private async Task SortKnjigeAsync(string sortBy)
        {
            if (string.IsNullOrEmpty(sortBy))
                return;

            await Task.Run(() =>
            {
                var sourceList = string.IsNullOrWhiteSpace(SearchText) ? Knjige : FilteredKnjige;
                var sortedList = sortBy switch
                {
                    "Naslov" => SortAscending
                        ? sourceList.OrderBy(k => k.Naslov).ToList()
                        : sourceList.OrderByDescending(k => k.Naslov).ToList(),
                    "Avtor" => SortAscending
                        ? sourceList.OrderBy(k => k.AvtorIme).ToList()
                        : sourceList.OrderByDescending(k => k.AvtorIme).ToList(),
                    "Kategorija" => SortAscending
                        ? sourceList.OrderBy(k => k.KategorijaIme).ToList()
                        : sourceList.OrderByDescending(k => k.KategorijaIme).ToList(),
                    "DatumIzdaje" => SortAscending
                        ? sourceList.OrderBy(k => k.DatumIzdaje).ToList()
                        : sourceList.OrderByDescending(k => k.DatumIzdaje).ToList(),
                    "ISBN" => SortAscending
                        ? sourceList.OrderBy(k => k.ISBN).ToList()
                        : sourceList.OrderByDescending(k => k.ISBN).ToList(),
                    _ => sourceList.ToList()
                };

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (string.IsNullOrWhiteSpace(SearchText))
                    {
                        Knjige.Clear();
                        foreach (var knjiga in sortedList)
                        {
                            Knjige.Add(knjiga);
                        }
                    }
                    else
                    {
                        FilteredKnjige.Clear();
                        foreach (var knjiga in sortedList)
                        {
                            FilteredKnjige.Add(knjiga);
                        }
                    }
                });
            });

            SortBy = sortBy;
            SortAscending = !SortAscending;
        }

        private async Task AddKnjigaAsync()
        {
            SelectedKnjiga = new Knjiga
            {
                DatumIzdaje = DateTime.Now,
                ISBN = "978-"
            };
            SelectedAvtor = null;
            SelectedKategorija = null;
            IsAddingOrEditing = true;
        }

        private async Task EditKnjigaAsync(Knjiga knjiga)
        {
            if (knjiga == null) return;

            SelectedKnjiga = new Knjiga
            {
                Id = knjiga.Id,
                Naslov = knjiga.Naslov,
                ISBN = knjiga.ISBN,
                DatumIzdaje = knjiga.DatumIzdaje,
                AvtorId = knjiga.AvtorId,
                KategorijaId = knjiga.KategorijaId
            };

            SelectedAvtor = Avtorji.FirstOrDefault(a => a.Id == knjiga.AvtorId);
            SelectedKategorija = Kategorije.FirstOrDefault(k => k.Id == knjiga.KategorijaId);
            IsAddingOrEditing = true;
        }

        private async Task DeleteKnjigaAsync(Knjiga knjiga)
        {
            if (knjiga == null) return;

            var confirm = await ShowConfirmationAsync(
                "Potrditev brisanja",
                $"Ali res želite izbrisati knjigo '{knjiga.Naslov}'?");

            if (!confirm) return;

            await ExecuteAsync(async () =>
            {
                var success = await _apiService.DeleteKnjigaAsync(knjiga.Id);
                if (success)
                {
                    Knjige.Remove(knjiga);
                    if (FilteredKnjige.Contains(knjiga))
                        FilteredKnjige.Remove(knjiga);

                    await ShowSuccessAsync("Knjiga je bila uspešno izbrisana.");
                }
                else
                {
                    throw new Exception("Brisanje knjige ni uspelo.");
                }
            });
        }

        private async Task SaveKnjigaAsync()
        {
            if (SelectedKnjiga == null) return;

            // Preverimo, ali so izbrani avtor in kategorija
            if (SelectedAvtor == null)
            {
                await ShowErrorAsync("Prosimo, izberite avtorja.");
                return;
            }

            if (SelectedKategorija == null)
            {
                await ShowErrorAsync("Prosimo, izberite kategorijo.");
                return;
            }

            // Nastavimo povezavi
            SelectedKnjiga.AvtorId = SelectedAvtor.Id;
            SelectedKnjiga.KategorijaId = SelectedKategorija.Id;

            // Validacija
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(SelectedKnjiga);
            var isValid = Validator.TryValidateObject(SelectedKnjiga, validationContext, validationResults, true);

            if (!isValid)
            {
                var errors = string.Join("\n", validationResults.Select(vr => vr.ErrorMessage));
                await ShowErrorAsync($"Prosimo, popravite naslednje napake:\n{errors}");
                return;
            }

            await ExecuteAsync(async () =>
            {
                if (SelectedKnjiga.Id == 0)
                {
                    // Dodaj novo knjigo
                    var newKnjiga = await _apiService.CreateKnjigaAsync(SelectedKnjiga);
                    newKnjiga.Avtor = SelectedAvtor;
                    newKnjiga.Kategorija = SelectedKategorija;
                    Knjige.Add(newKnjiga);
                    await ShowSuccessAsync("Knjiga je bila uspešno dodana.");
                }
                else
                {
                    // Posodobi obstojeèo knjigo
                    var updatedKnjiga = await _apiService.UpdateKnjigaAsync(SelectedKnjiga.Id, SelectedKnjiga);
                    updatedKnjiga.Avtor = SelectedAvtor;
                    updatedKnjiga.Kategorija = SelectedKategorija;

                    var existingKnjiga = Knjige.FirstOrDefault(k => k.Id == updatedKnjiga.Id);
                    if (existingKnjiga != null)
                    {
                        var index = Knjige.IndexOf(existingKnjiga);
                        Knjige[index] = updatedKnjiga;
                    }

                    await ShowSuccessAsync("Knjiga je bila uspešno posodobljena.");
                }

                IsAddingOrEditing = false;
                SelectedKnjiga = null;
                SelectedAvtor = null;
                SelectedKategorija = null;
                await FilterKnjigeAsync();
            });
        }

        private void CancelEdit()
        {
            IsAddingOrEditing = false;
            SelectedKnjiga = null;
            SelectedAvtor = null;
            SelectedKategorija = null;
        }

        private async Task RefreshAsync()
        {
            await LoadInitialDataAsync();
        }
    }
}