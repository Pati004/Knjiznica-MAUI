using Knjiznica_MAUI.Pages;


namespace Knjiznica_MAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registracija rout za navigacijo
        RegisterRoutes();

        // Nastavi začetno stran
        CurrentItem = Items.First();
    }

    private void RegisterRoutes()
    {
        // Registracija route-ov za programmatično navigacijo
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute(nameof(AvtorjiPage), typeof(AvtorjiPage));
        Routing.RegisterRoute(nameof(KategorijePage), typeof(KategorijePage));
        Routing.RegisterRoute(nameof(KnjigePage), typeof(KnjigePage));
        Routing.RegisterRoute(nameof(SearchPage), typeof(SearchPage));

        // Dodatni route-i za deep linking
        Routing.RegisterRoute("avtorji/dodaj", typeof(AvtorjiPage));
        Routing.RegisterRoute("kategorije/dodaj", typeof(KategorijePage));
        Routing.RegisterRoute("knjige/dodaj", typeof(KnjigePage));
        Routing.RegisterRoute("iskanje/rezultati", typeof(SearchPage));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        // Handler za nastavitve
        await DisplayAlert("Nastavitve",
            "Funkcionalnost nastavitev bo dodana v prihodnji verziji aplikacije.",
            "V redu");
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        // Handler za o aplikaciji
        string aboutText =
            "📚 Knjižnica MAUI\n\n" +
            "Verzija: 1.0.0\n" +
            "Razvito z: .NET MAUI 8.0\n" +
            "Platform: Android, iOS, Windows, macOS\n\n" +
            "Funkcionalnosti:\n" +
            "• Upravljanje avtorjev\n" +
            "• Upravljanje kategorij\n" +
            "• Upravljanje knjig\n" +
            "• Globalno iskanje\n" +
            "• Sortiranje in filtriranje\n" +
            "• CRUD operacije\n" +
            "• API integracija\n\n" +
            "© 2024 Knjižnica MAUI\n" +
            "Vsi pravice pridržane.";

        await DisplayAlert("O aplikaciji", aboutText, "V redu");
    }

    // Event handlers za navigacijske dogodke
    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        // Možnost za dodajanje custom logike pred navigacijo
        // npr. preverjanje neshranjenih sprememb
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);

        // Možnost za dodajanje custom logike po navigaciji
        // npr. analitika, logging
    }

    // Handler za hardware back button (Android)
    protected override bool OnBackButtonPressed()
    {
        // Custom logika za back button
        if (CurrentItem?.CurrentItem?.Route == "MainPage")
        {
            // Če smo na glavni strani, pokaži dialog za zaprtje aplikacije
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                var result = await DisplayAlert("Zapri aplikacijo",
                    "Ali res želite zapreti aplikacijo?",
                    "Da", "Ne");

                if (result)
                {
                    System.Environment.Exit(0);
                }
            });

            return true; // Prepreči default back behavior
        }

        return base.OnBackButtonPressed();
    }
}