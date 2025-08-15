using System.ComponentModel;
using System.Runtime.CompilerServices;
using Knjiznica_MAUI.Services;

namespace Knjiznica_MAUI.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        protected readonly ApiService _apiService;
        private bool _isBusy;
        private string _title = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _hasError;

        protected BaseViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                SetProperty(ref _errorMessage, value);
                HasError = !string.IsNullOrEmpty(value);
            }
        }

        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value,
            [CallerMemberName] string? propertyName = "",
            Action? onChanged = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            onChanged?.Invoke();
            OnPropertyChanged(propertyName);
            return true;
        }

        protected async Task ExecuteAsync(Func<Task> operation, bool showLoading = true)
        {
            if (IsBusy)
                return;

            try
            {
                if (showLoading)
                    IsBusy = true;

                ErrorMessage = string.Empty;
                await operation();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                await ShowErrorAsync(ex.Message);
            }
            finally
            {
                if (showLoading)
                    IsBusy = false;
            }
        }

        protected async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, T defaultValue = default!, bool showLoading = true)
        {
            if (IsBusy)
                return defaultValue;

            try
            {
                if (showLoading)
                    IsBusy = true;

                ErrorMessage = string.Empty;
                return await operation();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                await ShowErrorAsync(ex.Message);
                return defaultValue;
            }
            finally
            {
                if (showLoading)
                    IsBusy = false;
            }
        }

        protected virtual async Task ShowErrorAsync(string message)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Napaka", message, "V redu");
            }
        }

        protected virtual async Task ShowSuccessAsync(string message)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Uspeh", message, "V redu");
            }
        }

        protected virtual async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            if (Application.Current?.MainPage != null)
            {
                return await Application.Current.MainPage.DisplayAlert(title, message, "Da", "Ne");
            }
            return false;
        }

        public virtual void OnAppearing()
        {
            // Override in derived classes if needed
        }

        public virtual void OnDisappearing()
        {
            // Override in derived classes if needed
        }
    }
}