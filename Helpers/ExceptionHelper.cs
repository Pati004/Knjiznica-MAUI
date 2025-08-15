using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Knjiznica_MAUI.Constants;
using Microsoft.Extensions.Logging.Abstractions;

namespace Knjiznica_MAUI.Helpers
{
    public static class ExceptionHelper
    {
        private static readonly ILogger _logger =
            Application.Current?.Handler?.MauiContext?.Services?.GetService<ILogger<ExceptionHelper>>()
            ?? NullLogger<ExceptionHelper>.Instance;

        /// <summary>
        /// Obravnava različne vrste izjem in vrne uporabniku prijazen opis
        /// </summary>
        public static string GetUserFriendlyMessage(Exception exception)
        {
            try
            {
                _logger.LogError(exception, "Exception occurred");

                return exception switch
                {
                    TaskCanceledException or TimeoutException => AppConstants.ErrorMessages.TIMEOUT_ERROR,
                    HttpRequestException httpEx => GetHttpErrorMessage(httpEx),
                    UnauthorizedAccessException => AppConstants.ErrorMessages.UNAUTHORIZED_ERROR,
                    JsonException => "Napaka pri obdelavi podatkov s strežnika.",
                    ArgumentNullException => "Manjkajo obvezni podatki.",
                    ArgumentException => "Napačni vhodni podatki.",
                    InvalidOperationException => "Operacija ni dovoljena v trenutnem stanju.",
                    NotSupportedException => "Operacija ni podprta na tej napravi.",
                    FileNotFoundException => "Zahtevana datoteka ni bila najdena.",
                    DirectoryNotFoundException => "Zahtevana mapa ni bila najdena.",
                    UnauthorizedAccessException => "Nimate dovoljenja za dostop do tega vira.",
                    OutOfMemoryException => "Na napravi ni dovolj pomnilnika.",
                    _ => AppConstants.ErrorMessages.GENERIC_ERROR
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserFriendlyMessage");
                return AppConstants.ErrorMessages.GENERIC_ERROR;
            }
        }

        /// <summary>
        /// Pridobi sporočilo napake za HTTP izjeme
        /// </summary>
        private static string GetHttpErrorMessage(HttpRequestException httpException)
        {
            var message = httpException.Message?.ToLowerInvariant() ?? "";

            if (message.Contains("network") || message.Contains("connection") || message.Contains("resolve"))
                return AppConstants.ErrorMessages.NETWORK_ERROR;

            if (message.Contains("timeout"))
                return AppConstants.ErrorMessages.TIMEOUT_ERROR;

            if (message.Contains("unauthorized") || message.Contains("401"))
                return AppConstants.ErrorMessages.UNAUTHORIZED_ERROR;

            if (message.Contains("not found") || message.Contains("404"))
                return AppConstants.ErrorMessages.NOT_FOUND_ERROR;

            if (message.Contains("server") || message.Contains("500") || message.Contains("503"))
                return AppConstants.ErrorMessages.SERVER_ERROR;

            return AppConstants.ErrorMessages.NETWORK_ERROR;
        }

        /// <summary>
        /// Logira izjemo z dodatnimi kontekstualnimi informacijami
        /// </summary>
        public static void LogException(Exception exception, string context = "", object? additionalData = null)
        {
            try
            {
                var logMessage = $"Context: {context}";

                if (additionalData != null)
                {
                    var serializedData = JsonSerializer.Serialize(additionalData, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    logMessage += $"\nAdditional Data: {serializedData}";
                }

                _logger.LogError(exception, logMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LogException");
            }
        }

        /// <summary>
        /// Ustvari ExceptionInfo objekt z vsemi podrobnostmi
        /// </summary>
        public static ExceptionInfo CreateExceptionInfo(Exception exception, string context = "")
        {
            try
            {
                return new ExceptionInfo
                {
                    ExceptionType = exception.GetType().Name,
                    Message = exception.Message,
                    UserFriendlyMessage = GetUserFriendlyMessage(exception),
                    StackTrace = exception.StackTrace ?? "",
                    InnerException = exception.InnerException?.Message,
                    Context = context,
                    Timestamp = DateTime.Now,
                    DeviceInfo = GetDeviceInfo(),
                    AppVersion = AppInfo.VersionString,
                    Platform = DeviceInfo.Platform.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ExceptionInfo");
                return new ExceptionInfo
                {
                    ExceptionType = "Unknown",
                    Message = "Error occurred while creating exception info",
                    UserFriendlyMessage = AppConstants.ErrorMessages.GENERIC_ERROR,
                    Timestamp = DateTime.Now
                };
            }
        }

        /// <summary>
        /// Obravnava API response napake
        /// </summary>
        public static async Task<ApiErrorInfo> HandleApiErrorAsync(HttpResponseMessage response)
        {
            try
            {
                var errorInfo = new ApiErrorInfo
                {
                    StatusCode = (int)response.StatusCode,
                    ReasonPhrase = response.ReasonPhrase ?? "",
                    Timestamp = DateTime.Now
                };

                try
                {
                    var content = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        // Poskusi deserializirati API error response
                        var apiError = JsonSerializer.Deserialize<Dictionary<string, object>>(content);
                        errorInfo.ServerMessage = apiError?.GetValueOrDefault("message")?.ToString() ?? content;
                        errorInfo.ErrorCode = apiError?.GetValueOrDefault("code")?.ToString();
                    }
                }
                catch
                {
                    errorInfo.ServerMessage = "Unable to parse server error response";
                }

                errorInfo.UserFriendlyMessage = GetHttpStatusCodeMessage(response.StatusCode);

                _logger.LogWarning($"API Error: {errorInfo.StatusCode} - {errorInfo.ReasonPhrase}");

                return errorInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling API error");
                return new ApiErrorInfo
                {
                    StatusCode = 500,
                    UserFriendlyMessage = AppConstants.ErrorMessages.SERVER_ERROR,
                    Timestamp = DateTime.Now
                };
            }
        }

        /// <summary>
        /// Vrne uporabniku prijazen opis za HTTP status kode
        /// </summary>
        private static string GetHttpStatusCodeMessage(HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.BadRequest => "Napačna zahteva. Preverite vnesene podatke.",
                HttpStatusCode.Unauthorized => AppConstants.ErrorMessages.UNAUTHORIZED_ERROR,
                HttpStatusCode.Forbidden => "Dostop zavrnjen.",
                HttpStatusCode.NotFound => AppConstants.ErrorMessages.NOT_FOUND_ERROR,
                HttpStatusCode.MethodNotAllowed => "Metoda ni dovoljena.",
                HttpStatusCode.Conflict => "Konfikt podatkov. Element morda že obstaja.",
                HttpStatusCode.UnprocessableEntity => "Podatki niso veljavni.",
                HttpStatusCode.TooManyRequests => "Preveč zahtev. Poskusite znova pozneje.",
                HttpStatusCode.InternalServerError => AppConstants.ErrorMessages.SERVER_ERROR,
                HttpStatusCode.BadGateway => "Napaka komunikacije s strežnikom.",
                HttpStatusCode.ServiceUnavailable => "Storitev trenutno ni na voljo.",
                HttpStatusCode.GatewayTimeout => AppConstants.ErrorMessages.TIMEOUT_ERROR,
                _ => AppConstants.ErrorMessages.GENERIC_ERROR
            };
        }

        /// <summary>
        /// Preveri, ali je izjema posledica omrežne napake
        /// </summary>
        public static bool IsNetworkError(Exception exception)
        {
            return exception switch
            {
                HttpRequestException => true,
                TaskCanceledException => true,
                TimeoutException => true,
                _ when exception.Message?.Contains("network") == true => true,
                _ when exception.Message?.Contains("connection") == true => true,
                _ when exception.Message?.Contains("timeout") == true => true,
                _ => false
            };
        }

        /// <summary>
        /// Preveri, ali je napaka začasna (vredna ponovnega poskusa)
        /// </summary>
        public static bool IsRetryableError(Exception exception)
        {
            if (IsNetworkError(exception))
                return true;

            if (exception is HttpRequestException httpEx)
            {
                var message = httpEx.Message?.ToLowerInvariant() ?? "";
                return message.Contains("timeout") ||
                       message.Contains("503") ||
                       message.Contains("502") ||
                       message.Contains("504");
            }

            return false;
        }

        /// <summary>
        /// Ustvari crash report
        /// </summary>
        public static string CreateCrashReport(Exception exception, string context = "")
        {
            try
            {
                var report = new StringBuilder();
                report.AppendLine("=== CRASH REPORT ===");
                report.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                report.AppendLine($"App Version: {AppInfo.VersionString}");
                report.AppendLine($"Platform: {DeviceInfo.Platform}");
                report.AppendLine($"OS Version: {DeviceInfo.VersionString}");
                report.AppendLine($"Device: {DeviceInfo.Model}");
                report.AppendLine($"Context: {context}");
                report.AppendLine();

                report.AppendLine("=== EXCEPTION ===");
                report.AppendLine($"Type: {exception.GetType().Name}");
                report.AppendLine($"Message: {exception.Message}");
                report.AppendLine();

                if (exception.InnerException != null)
                {
                    report.AppendLine("=== INNER EXCEPTION ===");
                    report.AppendLine($"Type: {exception.InnerException.GetType().Name}");
                    report.AppendLine($"Message: {exception.InnerException.Message}");
                    report.AppendLine();
                }

                report.AppendLine("=== STACK TRACE ===");
                report.AppendLine(exception.StackTrace);

                return report.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating crash report");
                return $"Error creating crash report: {ex.Message}";
            }
        }

        /// <summary>
        /// Shrani crash report v datoteko
        /// </summary>
        public static async Task SaveCrashReportAsync(Exception exception, string context = "")
        {
            try
            {
                var crashReport = CreateCrashReport(exception, context);
                var fileName = $"crash_report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                await File.WriteAllTextAsync(filePath, crashReport);
                _logger.LogInformation($"Crash report saved: {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving crash report");
            }
        }

        /// <summary>
        /// Pridobi informacije o napravi
        /// </summary>
        private static string GetDeviceInfo()
        {
            try
            {
                return $"{DeviceInfo.Platform} {DeviceInfo.VersionString} - {DeviceInfo.Model}";
            }
            catch
            {
                return "Unknown Device";
            }
        }

        /// <summary>
        /// Izvede dejanje z retry logiko
        /// </summary>
        public static async Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> action,
            int maxRetries = 3,
            TimeSpan? delay = null,
            Func<Exception, bool>? shouldRetry = null)
        {
            var actualDelay = delay ?? TimeSpan.FromSeconds(1);
            var retryableCheck = shouldRetry ?? IsRetryableError;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await action();
                }
                catch (Exception ex) when (attempt < maxRetries && retryableCheck(ex))
                {
                    _logger.LogWarning($"Attempt {attempt} failed, retrying in {actualDelay.TotalSeconds}s: {ex.Message}");
                    await Task.Delay(actualDelay);
                    actualDelay = TimeSpan.FromMilliseconds(actualDelay.TotalMilliseconds * 1.5); // Exponential backoff
                }
            }

            // Final attempt without catching
            return await action();
        }
    }

    public class ExceptionInfo
    {
        public string ExceptionType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string UserFriendlyMessage { get; set; } = string.Empty;
        public string StackTrace { get; set; } = string.Empty;
        public string? InnerException { get; set; }
        public string Context { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string DeviceInfo { get; set; } = string.Empty;
        public string AppVersion { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
    }

    public class ApiErrorInfo
    {
        public int StatusCode { get; set; }
        public string ReasonPhrase { get; set; } = string.Empty;
        public string ServerMessage { get; set; } = string.Empty;
        public string? ErrorCode { get; set; }
        public string UserFriendlyMessage { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}