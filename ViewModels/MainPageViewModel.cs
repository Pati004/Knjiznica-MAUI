using System.Windows.Input;
using Knjiznica_MAUI.Services;
using static Android.Icu.Text.CaseMap;

namespace Knjiznica_MAUI.ViewModels
{
    public class MainPageViewModel : BaseViewModel
    {
        private int _totalAvtorji;
        private int _totalKategorije;
        private int _totalKnjige;
        private string _lastUpdateTime = string.Empty;

        public MainPageViewModel(ApiService apiService) : base(apiService)
        {
            Title = "Knjižnica MAUI";

            NavigateToAvtorjiCommand = new Command(async () => await NavigateToAvtorjiAsync());
            NavigateToKategorijeCommand = new Command(async () => await NavigateToKategorijeAsync());
            NavigateToKnjigeCommand = new Command(async () => await NavigateToKnjigeAsync());
            NavigateToSearchCommand = new Command(async () => await NavigateToSearchAsync());
            RefreshStatsCommand = new Command(async () => await LoadStatisticsAsync());
        }

        public int TotalAvtorji
        {
            get => _totalAvtorji;
            set => SetProperty(ref _totalAvtorji, value);
        }

        public int TotalKategorije
        {
            get => _totalKategorije;
            set => SetProperty(ref _totalKategorije, value);
        }

        public int TotalKnjige
        {
            get => _totalKnjige;
            set => SetProperty(ref _totalKnjige, value);
        }

        public string LastUpdateTime
        {
            get => _lastUpdateTime;
            set => SetProperty(ref _lastUpdateTime, value);
        }

        // Commands
        public ICommand NavigateToAvtorjiCommand { get; }
        public ICommand NavigateToKategorijeCommand { get; }
        public ICommand NavigateToKnjigeCommand { get; }
        public ICommand NavigateToSearchCommand { get; }
        public ICommand RefreshStatsCommand { get; }

        public override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadStatisticsAsync();
        }

        private async Task LoadStatisticsAsync()
        {
            await ExecuteAsync(async () =>
            {
                var avtorjiTask = _apiService.GetTotalAvtorjiCountAsync();
                var kategorijeTask = _apiService.GetTotalKategorijeCountAsync();
                var knjigeTask = _apiService.GetTotalKnjigeCountAsync();

                await Task.WhenAll(avtorjiTask, kategorijeTask, knjigeTask);

                TotalAvtorji = await avtorjiTask;
                TotalKategorije = await kategorijeTask;
                TotalKnjige = await knjigeTask;
                LastUpdateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            });
        }

        private async Task NavigateToAvtorjiAsync()
        {
            await Shell.Current.GoToAsync("//AvtorjiPage");
        }

        private async Task NavigateToKategorijeAsync()
        {
            await Shell.Current.GoToAsync("//KategorijePage");
        }

        private async Task NavigateToKnjigeAsync()
        {
            await Shell.Current.GoToAsync("//KnjigePage");
        }

        private async Task NavigateToSearchAsync()
        {
            await Shell.Current.GoToAsync("//SearchPage");
        }
    }
}