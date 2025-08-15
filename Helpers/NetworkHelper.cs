using System.Net.NetworkInformation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Knjiznica_MAUI.Helpers
{
    public static class NetworkHelper
    {
        private static readonly ILogger _logger =
            Application.Current?.Handler?.MauiContext?.Services?.GetService<ILogger<NetworkHelper>>()
            ?? NullLogger<NetworkHelper>.Instance;

        /// <summary>
        /// Preveri, ali je na voljo internetna povezava
        /// </summary>
        public static bool IsInternetAvailable()
        {
            try
            {
                var current = Connectivity.Current.NetworkAccess;
                var isConnected = current == NetworkAccess.Internet;

                _logger.LogDebug($"Network status: {current}, IsConnected: {isConnected}");
                return isConnected;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri preverjanju internetne povezave");
                return false;
            }
        }

        /// <summary>
        /// Preveri, ali je dosegljiv določen host
        /// </summary>
        public static async Task<bool> IsHostReachableAsync(string host, int timeout = 5000)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(host, timeout);
                var isReachable = reply.Status == IPStatus.Success;

                _logger.LogDebug($"Ping to {host}: {reply.Status}, Time: {reply.RoundtripTime}ms");
                return isReachable;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri ping testu za {host}");
                return false;
            }
        }

        /// <summary>
        /// Vrne tip trenutne internetne povezave
        /// </summary>
        public static string GetConnectionType()
        {
            try
            {
                var profiles = Connectivity.Current.ConnectionProfiles;

                if (profiles.Contains(ConnectionProfile.WiFi))
                    return "WiFi";
                else if (profiles.Contains(ConnectionProfile.Cellular))
                    return "Mobilni podatki";
                else if (profiles.Contains(ConnectionProfile.Ethernet))
                    return "Ethernet";
                else if (profiles.Contains(ConnectionProfile.Bluetooth))
                    return "Bluetooth";
                else
                    return "Neznano";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri določanju tipa povezave");
                return "Napaka";
            }
        }

        /// <summary>
        /// Preveri hitrost internetne povezave
        /// </summary>
        public static async Task<NetworkSpeed> TestNetworkSpeedAsync(string testUrl = "https://www.google.com")
        {
            var result = new NetworkSpeed();

            try
            {
                if (!IsInternetAvailable())
                {
                    result.IsSuccess = false;
                    result.ErrorMessage = "Ni internetne povezave";
                    return result;
                }

                using var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(10);

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                var response = await httpClient.GetAsync(testUrl);
                stopwatch.Stop();

                result.IsSuccess = response.IsSuccessStatusCode;
                result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;

                if (result.ResponseTimeMs < 100)
                    result.SpeedCategory = "Odlična";
                else if (result.ResponseTimeMs < 300)
                    result.SpeedCategory = "Dobra";
                else if (result.ResponseTimeMs < 1000)
                    result.SpeedCategory = "Povprečna";
                else
                    result.SpeedCategory = "Počasna";

                _logger.LogDebug($"Network speed test: {result.ResponseTimeMs}ms ({result.SpeedCategory})");
            }
            catch (TaskCanceledException)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "Test hitrosti se je časovno iztekel";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
                _logger.LogError(ex, "Napaka pri testu hitrosti omrežja");
            }

            return result;
        }

        /// <summary>
        /// Registrira listener za spremembe v povezljivosti
        /// </summary>
        public static void RegisterConnectivityListener(Action<bool> onConnectivityChanged)
        {
            try
            {
                Connectivity.Current.ConnectivityChanged += (sender, args) =>
                {
                    var isConnected = args.NetworkAccess == NetworkAccess.Internet;
                    _logger.LogInformation($"Connectivity changed: {isConnected}");
                    onConnectivityChanged?.Invoke(isConnected);
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri registraciji connectivity listener");
            }
        }

        /// <summary>
        /// Vrne podrobne informacije o omrežju
        /// </summary>
        public static NetworkInfo GetNetworkInfo()
        {
            var info = new NetworkInfo();

            try
            {
                info.IsConnected = IsInternetAvailable();
                info.ConnectionType = GetConnectionType();
                info.ConnectionProfiles = Connectivity.Current.ConnectionProfiles.ToList();
                info.NetworkAccess = Connectivity.Current.NetworkAccess.ToString();

                _logger.LogDebug($"Network info: {info.IsConnected}, {info.ConnectionType}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri pridobivanju omrežnih informacij");
                info.ErrorMessage = ex.Message;
            }

            return info;
        }
    }

    public class NetworkSpeed
    {
        public bool IsSuccess { get; set; }
        public long ResponseTimeMs { get; set; }
        public string SpeedCategory { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class NetworkInfo
    {
        public bool IsConnected { get; set; }
        public string ConnectionType { get; set; } = string.Empty;
        public List<ConnectionProfile> ConnectionProfiles { get; set; } = new();
        public string NetworkAccess { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}