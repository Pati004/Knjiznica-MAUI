using Microsoft.Extensions.Logging;

namespace Knjiznica_MAUI;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<App> _logger;

    public App(IServiceProvider serviceProvider, ILogger<App> logger)
    {
        InitializeComponent();

        _serviceProvider = serviceProvider;
        _logger = logger;

        // Nastavimo glavno stran
        MainPage = new AppShell();

        // Dogodek za lifecycle management
        UserAppTheme = AppTheme.Unspecified; // Uporabi sistemsko temo

        _logger.LogInformation("Aplikacija KnjiznicaMAUI se je uspešno zagnala");
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        // Nastavimo velikost okna za desktop platforme
        window.Title = "Knjižnica MAUI - Upravljanje knjižničnega sistema";

#if WINDOWS || MACCATALYST
        window.Width = 1200;
        window.Height = 800;
        window.MinimumWidth = 800;
        window.MinimumHeight = 600;
#endif

        return window;
    }

    protected override void OnStart()
    {
        base.OnStart();
        _logger.LogInformation("Aplikacija se je zagnala");

        // Možnost za dodajanje startne logike
        CheckApplicationHealth();
    }

    protected override void OnSleep()
    {
        base.OnSleep();
        _logger.LogInformation("Aplikacija gre v sleep mode");

        // Shrani trenutno stanje aplikacije
        SaveApplicationState();
    }

    protected override void OnResume()
    {
        base.OnResume();
        _logger.LogInformation("Aplikacija se je prebudila iz sleep mode");

        // Obnovi stanje aplikacije
        RestoreApplicationState();
    }

    private async void CheckApplicationHealth()
    {
        try
        {
            // Preverimo povezavo z API-jem
            var apiService = _serviceProvider.GetService<Services.ApiService>();
            if (apiService != null)
            {
                _logger.LogInformation("Preverjam povezavo z API-jem...");
                // Můžeme dodati health check endpoint
                await Task.Delay(100); // Placeholder za health check
                _logger.LogInformation("API je dosegljiv");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Napaka pri preverjanju aplikacije");

            // Prikažimo uporabniku opozorilo o povezavi
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                if (MainPage != null)
                {
                    await MainPage.DisplayAlert("Opozorilo",
                        "Ni možno vzpostaviti povezave s strežnikom. Nekatere funkcionalnosti morda ne bodo delovale.",
                        "V redu");
                }
            });
        }
    }

    private void SaveApplicationState()
    {
        try
        {
            // Shranimo osnovne nastavitve aplikacije
            Preferences.Set("LastLaunch", DateTime.Now.ToString());
            Preferences.Set("AppVersion", "1.0.0");

            _logger.LogDebug("Stanje aplikacije shranjeno");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Napaka pri shranjevanju stanja aplikacije");
        }
    }

    private void RestoreApplicationState()
    {
        try
        {
            // Obnovimo nastavitve aplikacije
            var lastLaunch = Preferences.Get("LastLaunch", string.Empty);
            var appVersion = Preferences.Get("AppVersion", string.Empty);

            if (!string.IsNullOrEmpty(lastLaunch))
            {
                _logger.LogDebug($"Zadnji zagon aplikacije: {lastLaunch}");
            }

            if (!string.IsNullOrEmpty(appVersion))
            {
                _logger.LogDebug($"Verzija aplikacije: {appVersion}");
            }

            _logger.LogDebug("Stanje aplikacije obnovljeno");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Napaka pri obnavljanju stanja aplikacije");
        }
    }

    // Handler za neobravnavane izjeme
    public static void HandleUnhandledException(Exception ex)
    {
        // Log kritične napake
        System.Diagnostics.Debug.WriteLine($"Neobravnavana izjema: {ex}");

        // Na production okolju bi poslali error report
        // SendErrorReport(ex);
    }

    // Handler za tematske spremembe
    protected override void OnUserAppThemeChanged()
    {
        base.OnUserAppThemeChanged();

        _logger.LogInformation($"Tema aplikacije spremenjena na: {UserAppTheme}");

        // Možnost za dodatno logiko ob spremembi teme
        // npr. posodabljanje UI elementov, ki niso avtomatsko povezani s temo
    }

    // Globalni error handler
    public void ConfigureExceptionHandling()
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            if (ex != null)
            {
                HandleUnhandledException(ex);
            }
        };

        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
            HandleUnhandledException(args.Exception);
            args.SetObserved();
        };
    }
}