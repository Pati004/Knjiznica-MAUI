using Microsoft.Extensions.Logging;
using Knjiznica_MAUI.Services;
using Knjiznica_MAUI.ViewModels;
using Knjiznica_MAUI.Pages;
using Knjiznica_MAUI.Converters;

namespace Knjiznica_MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register Services
        builder.Services.AddSingleton<ApiService>();

        // Register ViewModels as Transient (nove instance za vsako uporabo)
        builder.Services.AddTransient<MainPageViewModel>();
        builder.Services.AddTransient<AvtorjiViewModel>();
        builder.Services.AddTransient<KategorijeViewModel>();
        builder.Services.AddTransient<KnjigeViewModel>();
        builder.Services.AddTransient<SearchViewModel>();

        // Register Pages as Transient
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<AvtorjiPage>();
        builder.Services.AddTransient<KategorijePage>();
        builder.Services.AddTransient<KnjigePage>();
        builder.Services.AddTransient<SearchPage>();

        // Register Converters
        builder.Services.AddSingleton<SearchResultTitleConverter>();
        builder.Services.AddSingleton<SearchResultSubtitleConverter>();
        builder.Services.AddSingleton<SearchResultColorConverter>();
        builder.Services.AddSingleton<SearchResultTypeConverter>();
        builder.Services.AddSingleton<StringToBoolConverter>();
        builder.Services.AddSingleton<InvertedBoolConverter>();

        // Configure HttpClient for ApiService
        builder.Services.AddHttpClient<ApiService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Add("User-Agent", "KnjiznicaMAUI/1.0");
        });

        // Configuration for different platforms
#if DEBUG
        builder.Logging.AddDebug();
        builder.Logging.SetMinimumLevel(LogLevel.Debug);
#else
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
#endif

        // Platform-specific configurations
#if ANDROID
        builder.Services.Configure<ApiServiceOptions>(options =>
        {
            options.BaseUrl = "http://10.0.2.2:5000/api/"; // Android emulator
        });
#elif WINDOWS
        builder.Services.Configure<ApiServiceOptions>(options =>
        {
            options.BaseUrl = "https://localhost:7253/api/"; // Windows localhost
        });
#elif IOS || MACCATALYST
        builder.Services.Configure<ApiServiceOptions>(options =>
        {
            options.BaseUrl = "https://localhost:7253/api/"; // iOS/macOS localhost
        });
#endif

        return builder.Build();
    }
}

// Configuration class for ApiService options
public class ApiServiceOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public bool EnableLogging { get; set; } = true;
}