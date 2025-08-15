using Microsoft.Extensions.Logging;
using Knjiznica_MAUI.Constants;
using Microsoft.Extensions.Logging.Abstractions;

namespace Knjiznica_MAUI.Helpers
{
    public static class NotificationHelper
    {
        private static readonly ILogger _logger =
            Application.Current?.Handler?.MauiContext?.Services?.GetService<ILogger<NotificationHelper>>()
            ?? NullLogger<NotificationHelper>.Instance;

        /// <summary>
        /// Prikaže success toast sporočilo
        /// </summary>
        public static async Task ShowSuccessAsync(string message, string title = "Uspeh")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(title, message, "V redu");
                    _logger.LogInformation($"Success notification shown: {message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu success sporočila: {message}");
            }
        }

        /// <summary>
        /// Prikaže error sporočilo
        /// </summary>
        public static async Task ShowErrorAsync(string message, string title = "Napaka")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(title, message, "V redu");
                    _logger.LogWarning($"Error notification shown: {message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu error sporočila: {message}");
            }
        }

        /// <summary>
        /// Prikaže warning sporočilo
        /// </summary>
        public static async Task ShowWarningAsync(string message, string title = "Opozorilo")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(title, message, "V redu");
                    _logger.LogInformation($"Warning notification shown: {message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu warning sporočila: {message}");
            }
        }

        /// <summary>
        /// Prikaže info sporočilo
        /// </summary>
        public static async Task ShowInfoAsync(string message, string title = "Informacija")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(title, message, "V redu");
                    _logger.LogInformation($"Info notification shown: {message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu info sporočila: {message}");
            }
        }

        /// <summary>
        /// Prikaže confirmation dialog
        /// </summary>
        public static async Task<bool> ShowConfirmationAsync(string message, string title = "Potrditev", string acceptText = "Da", string cancelText = "Ne")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    var result = await Application.Current.MainPage.DisplayAlert(title, message, acceptText, cancelText);
                    _logger.LogInformation($"Confirmation dialog shown: {message}, Result: {result}");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu confirmation dialoga: {message}");
                return false;
            }
        }

        /// <summary>
        /// Prikaže action sheet z možnostmi
        /// </summary>
        public static async Task<string> ShowActionSheetAsync(string title, string cancel, string destruction, params string[] buttons)
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    var result = await Application.Current.MainPage.DisplayActionSheet(title, cancel, destruction, buttons);
                    _logger.LogInformation($"Action sheet shown: {title}, Selected: {result}");
                    return result ?? string.Empty;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu action sheet: {title}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Prikaže prompt dialog za vnos besedila
        /// </summary>
        public static async Task<string> ShowPromptAsync(string title, string message, string placeholder = "", string initialValue = "", string acceptText = "V redu", string cancelText = "Prekliči")
        {
            try
            {
                if (Application.Current?.MainPage != null)
                {
                    var result = await Application.Current.MainPage.DisplayPromptAsync(title, message, acceptText, cancelText, placeholder, -1, null, initialValue);
                    _logger.LogInformation($"Prompt dialog shown: {title}");
                    return result ?? string.Empty;
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu prompt dialoga: {title}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Prikaže loading sporočilo
        /// </summary>
        public static async Task ShowLoadingAsync(string message = "Nalagam...")
        {
            try
            {
                // V resničnih aplikacijah bi tukaj uporabili toast ali custom loading component
                _logger.LogInformation($"Loading started: {message}");

                // Placeholder - v production bi implementirali toast notifications
                await Task.Delay(100);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri prikazu loading sporočila: {message}");
            }
        }

        /// <summary>
        /// Skrije loading sporočilo
        /// </summary>
        public static async Task HideLoadingAsync()
        {
            try
            {
                _logger.LogInformation("Loading hidden");
                await Task.Delay(50);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri skrivanju loading sporočila");
            }
        }

        /// <summary>
        /// Prikaže network error sporočilo
        /// </summary>
        public static async Task ShowNetworkErrorAsync()
        {
            await ShowErrorAsync(
                AppConstants.ErrorMessages.NETWORK_ERROR,
                "Povezovalna napaka");
        }

        /// <summary>
        /// Prikaže server error sporočilo
        /// </summary>
        public static async Task ShowServerErrorAsync()
        {
            await ShowErrorAsync(
                AppConstants.ErrorMessages.SERVER_ERROR,
                "Strežniška napaka");
        }

        /// <summary>
        /// Prikaže timeout error sporočilo
        /// </summary>
        public static async Task ShowTimeoutErrorAsync()
        {
            await ShowErrorAsync(
                AppConstants.ErrorMessages.TIMEOUT_ERROR,
                "Časovna napaka");
        }

        /// <summary>
        /// Prikaže validation error sporočilo
        /// </summary>
        public static async Task ShowValidationErrorAsync(List<string> errors)
        {
            var message = string.Join("\n", errors);
            await ShowErrorAsync(message, "Napaka pri validaciji");
        }

        /// <summary>
        /// Prikaže validation error sporočilo
        /// </summary>
        public static async Task ShowValidationErrorAsync(string error)
        {
            await ShowErrorAsync(error, "Napaka pri validaciji");
        }

        /// <summary>
        /// Prikaže delete confirmation dialog
        /// </summary>
        public static async Task<bool> ShowDeleteConfirmationAsync(string itemName, string itemType = "element")
        {
            var message = $"Ali res želite izbrisati {itemType} '{itemName}'?\n\nTega dejanja ni mogoče razveljaviti.";
            return await ShowConfirmationAsync(message, "Potrditev brisanja", "Izbriši", "Prekliči");
        }

        /// <summary>
        /// Prikaže unsaved changes warning
        /// </summary>
        public static async Task<bool> ShowUnsavedChangesWarningAsync()
        {
            return await ShowConfirmationAsync(
                AppConstants.ConfirmationMessages.DISCARD_CHANGES,
                "Neshranjene spremembe",
                "Zavrzi",
                "Prekliči");
        }

        /// <summary>
        /// Prikaže exit confirmation dialog
        /// </summary>
        public static async Task<bool> ShowExitConfirmationAsync()
        {
            return await ShowConfirmationAsync(
                AppConstants.ConfirmationMessages.EXIT_APP,
                "Zapri aplikacijo",
                "Zapri",
                "Prekliči");
        }

        /// <summary>
        /// Prikaže custom notification z različnimi tipi
        /// </summary>
        public static async Task ShowNotificationAsync(NotificationType type, string message, string title = "")
        {
            var notificationTitle = string.IsNullOrEmpty(title) ? GetDefaultTitle(type) : title;

            switch (type)
            {
                case NotificationType.Success:
                    await ShowSuccessAsync(message, notificationTitle);
                    break;
                case NotificationType.Error:
                    await ShowErrorAsync(message, notificationTitle);
                    break;
                case NotificationType.Warning:
                    await ShowWarningAsync(message, notificationTitle);
                    break;
                case NotificationType.Info:
                    await ShowInfoAsync(message, notificationTitle);
                    break;
                default:
                    await ShowInfoAsync(message, notificationTitle);
                    break;
            }
        }

        /// <summary>
        /// Vrne privzeti naslov glede na tip obvestila
        /// </summary>
        private static string GetDefaultTitle(NotificationType type)
        {
            return type switch
            {
                NotificationType.Success => "Uspeh",
                NotificationType.Error => "Napaka",
                NotificationType.Warning => "Opozorilo",
                NotificationType.Info => "Informacija",
                _ => "Obvestilo"
            };
        }

        /// <summary>
        /// Vibrira napravo (če je podprta)
        /// </summary>
        public static async Task VibrateAsync(int milliseconds = 100)
        {
            try
            {
                if (Vibration.Default.IsSupported)
                {
                    Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(milliseconds));
                    _logger.LogDebug($"Device vibrated for {milliseconds}ms");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri vibraciji naprave");
            }
        }

        /// <summary>
        /// Predvaja sistemski zvok (če je podprt)
        /// </summary>
        public static async Task PlaySystemSoundAsync()
        {
            try
            {
                // Platform-specific sound implementation would go here
                _logger.LogDebug("System sound played");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri predvajanju sistemskega zvoka");
            }
        }
    }

    public enum NotificationType
    {
        Success,
        Error,
        Warning,
        Info
    }
}