using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Android;

namespace Knjiznica_MAUI.Platforms.Android;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
    ScreenOrientation = ScreenOrientation.Portrait)]
public class MainActivity : MauiAppCompatActivity
{
    private const int RequestLocationPermission = 1000;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Nastavi barvo status bara
        SetStatusBarColor();

        // Zahtevaj potrebne dovoljejna
        RequestPermissions();

        // Konfiguriraj notifikacije
        ConfigureNotifications();
    }

    private void SetStatusBarColor()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Lollipop)
        {
            Window?.SetStatusBarColor(global::Android.Graphics.Color.ParseColor("#512BD4"));
        }
    }

    private void RequestPermissions()
    {
        // Seznam dovoljenj, ki jih potrebuje aplikacija
        var permissions = new[]
        {
            Manifest.Permission.Internet,
            Manifest.Permission.AccessNetworkState,
            Manifest.Permission.WriteExternalStorage,
            Manifest.Permission.ReadExternalStorage
        };

        var permissionsToRequest = new List<string>();

        foreach (var permission in permissions)
        {
            if (ContextCompat.CheckSelfPermission(this, permission) != Permission.Granted)
            {
                permissionsToRequest.Add(permission);
            }
        }

        if (permissionsToRequest.Any())
        {
            ActivityCompat.RequestPermissions(this, permissionsToRequest.ToArray(), RequestLocationPermission);
        }
    }

    private void ConfigureNotifications()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(
                "knjiznica_channel",
                "Knjižnica obvestila",
                NotificationImportance.Default)
            {
                Description = "Obvestila za knjižnično aplikacijo"
            };

            var notificationManager = NotificationManager.FromContext(this);
            notificationManager?.CreateNotificationChannel(channel);
        }
    }

    public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
    {
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

        if (requestCode == RequestLocationPermission)
        {
            for (int i = 0; i < permissions.Length; i++)
            {
                if (grantResults[i] == Permission.Granted)
                {
                    System.Diagnostics.Debug.WriteLine($"Dovoljenje {permissions[i]} odobreno");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Dovoljenje {permissions[i]} zavrnjeno");

                    // Prikaži sporočilo uporabniku o pomembnosti dovoljenj
                    if (permissions[i] == Manifest.Permission.Internet)
                    {
                        ShowPermissionDeniedDialog("Internet", "Za pravilno delovanje aplikacije je potreben dostop do interneta.");
                    }
                }
            }
        }
    }

    private void ShowPermissionDeniedDialog(string permissionType, string message)
    {
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle($"Dovoljenje {permissionType} zavrnjeno");
        builder.SetMessage(message);
        builder.SetPositiveButton("V redu", (sender, args) => { });
        builder.SetNegativeButton("Nastavitve", (sender, args) =>
        {
            // Odpri nastavitve aplikacije
            var intent = new global::Android.Content.Intent(global::Android.Provider.Settings.ActionApplicationDetailsSettings);
            intent.SetData(global::Android.Net.Uri.Parse($"package:{PackageName}"));
            StartActivity(intent);
        });
        builder.Show();
    }

    protected override void OnNewIntent(global::Android.Content.Intent? intent)
    {
        base.OnNewIntent(intent);

        // Handler za deep linking
        if (intent?.Data != null)
        {
            var uri = intent.Data.ToString();
            System.Diagnostics.Debug.WriteLine($"Deep link prejet: {uri}");

            // Preusmeri na ustrezno stran v aplikaciji
            HandleDeepLink(uri);
        }
    }

    private void HandleDeepLink(string uri)
    {
        try
        {
            // Primer deep linking logike
            if (uri.Contains("avtorji"))
            {
                Shell.Current.GoToAsync("//AvtorjiPage");
            }
            else if (uri.Contains("kategorije"))
            {
                Shell.Current.GoToAsync("//KategorijePage");
            }
            else if (uri.Contains("knjige"))
            {
                Shell.Current.GoToAsync("//KnjigePage");
            }
            else if (uri.Contains("search"))
            {
                Shell.Current.GoToAsync("//SearchPage");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Napaka pri deep linking: {ex.Message}");
        }
    }

    public override void OnBackPressed()
    {
        // Custom logika za back button
        var currentPage = Shell.Current?.CurrentPage;

        if (currentPage != null)
        {
            // Če smo na glavni strani, pokaži dialog za zaprtje
            if (currentPage.GetType().Name == "MainPage")
            {
                ShowExitConfirmDialog();
                return;
            }
        }

        base.OnBackPressed();
    }

    private void ShowExitConfirmDialog()
    {
        var builder = new AlertDialog.Builder(this);
        builder.SetTitle("Zapri aplikacijo");
        builder.SetMessage("Ali res želite zapreti aplikacijo?");
        builder.SetPositiveButton("Da", (sender, args) =>
        {
            FinishAffinity(); // Zapri aplikacijo popolnoma
        });
        builder.SetNegativeButton("Ne", (sender, args) => { });
        builder.Show();
    }

    protected override void OnResume()
    {
        base.OnResume();

        // Nastavi orientacijo
        RequestedOrientation = ScreenOrientation.Portrait;

        System.Diagnostics.Debug.WriteLine("Android MainActivity: OnResume");
    }

    protected override void OnPause()
    {
        base.OnPause();
        System.Diagnostics.Debug.WriteLine("Android MainActivity: OnPause");
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        System.Diagnostics.Debug.WriteLine("Android MainActivity: OnDestroy");
    }
}