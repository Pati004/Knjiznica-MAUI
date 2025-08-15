using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using Knjiznica_MAUI.Models;
using Knjiznica_MAUI.Services;
using static Android.Icu.Text.CaseMap;

namespace Knjiznica_MAUI.ViewModels
{
    public class AvtorjiViewModel : BaseViewModel
    {
        private ObservableCollection<Avtor> _avtorji = new();
        private ObservableCollection<Avtor> _filteredAvtorji = new();
        private Avtor? _selectedAvtor;
        private string _searchText = string.Empty;
        private bool _isAddingOrEditing;
        private string _sortBy = "Ime";
        private bool _sortAscending = true;

        public AvtorjiViewModel(ApiService apiService) : base(apiService)
        {
            Title = "Avtorji";

            LoadAvtorjiCommand = new Command(async () => await LoadAvtorjiAsync());
            AddAvtorCommand = new Command(async () => await AddAvtorAsync());
            EditAvtorCommand = new Command<Avtor>(async (avtor) => await EditAvtorAsync(avtor));
            DeleteAvtorCommand = new Command<Avtor>(async (avtor) => await DeleteAvtorAsync(avtor));
            SaveAvtorCommand = new Command(async () => await SaveAvtorAsync());
            CancelCommand = new Command(() => CancelEdit());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SortCommand = new Command<string>(async (sortBy) => await SortAvtorjiAsync(sortBy));
        }

        // Properties
        public ObservableCollection<Avtor> Avtorji
        {
            get => _avtorji;
            set => SetProperty(ref _avtorji, value);
        }

        public ObservableCollection<Avtor> FilteredAvtorji
        {
            get => _filteredAvtorji;
            set => SetProperty(ref _filteredAvtorji, value);
        }

        public Avtor? SelectedAvtor
        {
            get => _selectedAvtor;
            set => SetProperty(ref _selectedAvtor, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    _ = FilterAvtorjiAsync();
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
        public ICommand LoadAvtorjiCommand { get; }
        public ICommand AddAvtorCommand { get; }
        public ICommand EditAvtorCommand { get; }
        public ICommand DeleteAvtorCommand { get; }
        public ICommand SaveAvtorCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SortCommand { get; }

        public override async void OnAppearing()
        {
            base.OnAppearing();
            if (!Avtorji.Any())
            {
                await LoadAvtorjiAsync();
            }
        }

        private async Task LoadAvtorjiAsync()
        {
            await ExecuteAsync(async () =>
            {
                var avtorji = await _apiService.GetAvtorjiAsync();

                Avtorji.Clear();
                foreach (var avtor in avtorji)
                {
                    Avtorji.Add(avtor);
                }

                await SortAvtorjiAsync(SortBy);
            });
        }

        private async Task FilterAvtorjiAsync()
        {
            await Task.Run(() =>
            {
                var filtered = string.IsNullOrWhiteSpace(SearchText)
                    ? Avtorji.ToList()
                    : Avtorji.Where(a => a.SearchText.Contains(SearchText.ToLowerInvariant())).ToList();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    FilteredAvtorji.Clear();
                    foreach (var avtor in filtered)
                    {
                        FilteredAvtorji.Add(avtor);
                    }
                });
            });
        }

        private async Task SortAvtorjiAsync(string sortBy)
        {
            if (string.IsNullOrEmpty(sortBy))
                return;

            await Task.Run(() =>
            {
                var sourceList = string.IsNullOrWhiteSpace(SearchText) ? Avtorji : FilteredAvtorji;
                var sortedList = sortBy switch
                {
                    "Ime" => SortAscending
                        ? sourceList.OrderBy(a => a.Ime).ToList()
                        : sourceList.OrderByDescending(a => a.Ime).ToList(),
                    "Priimek" => SortAscending
                        ? sourceList.OrderBy(a => a.Priimek).ToList()
                        : sourceList.OrderByDescending(a => a.Priimek).ToList(),
                    "Email" => SortAscending
                        ? sourceList.OrderBy(a => a.Email).ToList()
                        : sourceList.OrderByDescending(a => a.Email).ToList(),
                    "DatumRojstva" => SortAscending
                        ? sourceList.OrderBy(a => a.DatumRojstva).ToList()
                        : sourceList.OrderByDescending(a => a.DatumRojstva).ToList(),
                    _ => sourceList.ToList()
                };

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (string.IsNullOrWhiteSpace(SearchText))
                    {
                        Avtorji.Clear();
                        foreach (var avtor in sortedList)
                        {
                            Avtorji.Add(avtor);
                        }
                    }
                    else
                    {
                        FilteredAvtorji.Clear();
                        foreach (var avtor in sortedList)
                        {
                            FilteredAvtorji.Add(avtor);
                        }
                    }
                });
            });

            SortBy = sortBy;
            SortAscending = !SortAscending;
        }

        private async Task AddAvtorAsync()
        {
            SelectedAvtor = new Avtor
            {
                DatumRojstva = DateTime.Now.AddYears(-30)
            };
            IsAddingOrEditing = true;
        }

        private async Task EditAvtorAsync(Avtor avtor)
        {
            if (avtor == null) return;

            SelectedAvtor = new Avtor
            {
                Id = avtor.Id,
                Ime = avtor.Ime,
                Priimek = avtor.Priimek,
                DatumRojstva = avtor.DatumRojstva,
                Email = avtor.Email,
                Biografija = avtor.Biografija
            };
            IsAddingOrEditing = true;
        }

        private async Task DeleteAvtorAsync(Avtor avtor)
        {
            if (avtor == null) return;

            var confirm = await ShowConfirmationAsync(
                "Potrditev brisanja",
                $"Ali res želite izbrisati avtorja {avtor.PolnoIme}?");

            if (!confirm) return;

            await ExecuteAsync(async () =>
            {
                var success = await _apiService.DeleteAvtorAsync(avtor.Id);
                if (success)
                {
                    Avtorji.Remove(avtor);
                    if (FilteredAvtorji.Contains(avtor))
                        FilteredAvtorji.Remove(avtor);

                    await ShowSuccessAsync("Avtor je bil uspešno izbrisan.");
                }
                else
                {
                    throw new Exception("Brisanje avtorja ni uspelo.");
                }
            });
        }

        private async Task SaveAvtorAsync()
        {
            if (SelectedAvtor == null) return;

            // Validacija
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(SelectedAvtor);
            var isValid = Validator.TryValidateObject(SelectedAvtor, validationContext, validationResults, true);

            if (!isValid)
            {
                var errors = string.Join("\n", validationResults.Select(vr => vr.ErrorMessage));
                await ShowErrorAsync($"Prosimo, popravite naslednje napake:\n{errors}");
                return;
            }

            await ExecuteAsync(async () =>
            {
                if (SelectedAvtor.Id == 0)
                {
                    // Dodaj novega avtorja
                    var newAvtor = await _apiService.CreateAvtorAsync(SelectedAvtor);
                    Avtorji.Add(newAvtor);
                    await ShowSuccessAsync("Avtor je bil uspešno dodan.");
                }
                else
                {
                    // Posodobi obstojeèega avtorja
                    var updatedAvtor = await _apiService.UpdateAvtorAsync(SelectedAvtor.Id, SelectedAvtor);

                    var existingAvtor = Avtorji.FirstOrDefault(a => a.Id == updatedAvtor.Id);
                    if (existingAvtor != null)
                    {
                        var index = Avtorji.IndexOf(existingAvtor);
                        Avtorji[index] = updatedAvtor;
                    }

                    await ShowSuccessAsync("Avtor je bil uspešno posodobljen.");
                }

                IsAddingOrEditing = false;
                SelectedAvtor = null;
                await FilterAvtorjiAsync();
            });
        }

        private void CancelEdit()
        {
            IsAddingOrEditing = false;
            SelectedAvtor = null;
        }

        private async Task RefreshAsync()
        {
            await LoadAvtorjiAsync();
        }
    }
}