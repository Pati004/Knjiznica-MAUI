using System.Text.RegularExpressions;
using System.Globalization;
using Knjiznica_MAUI.Constants;
using System.Text;

namespace Knjiznica_MAUI.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Preveri, ali je string prazen ali null
        /// </summary>
        public static bool IsNullOrEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// Preveri, ali je string prazen, null ali samo whitespace
        /// </summary>
        public static bool IsNullOrWhiteSpace(this string? value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Skrajša string na določeno dolžino in doda ...
        /// </summary>
        public static string Truncate(this string value, int maxLength, string suffix = "...")
        {
            if (value.IsNullOrEmpty() || value.Length <= maxLength)
                return value ?? string.Empty;

            return value.Substring(0, maxLength - suffix.Length) + suffix;
        }

        /// <summary>
        /// Kapitalizira prvo črko
        /// </summary>
        public static string Capitalize(this string value)
        {
            if (value.IsNullOrEmpty())
                return value ?? string.Empty;

            return char.ToUpper(value[0]) + value.Substring(1).ToLower();
        }

        /// <summary>
        /// Spremeni string v Title Case
        /// </summary>
        public static string ToTitleCase(this string value)
        {
            if (value.IsNullOrEmpty())
                return value ?? string.Empty;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLower());
        }

        /// <summary>
        /// Odstrani HTML tage
        /// </summary>
        public static string StripHtml(this string value)
        {
            if (value.IsNullOrEmpty())
                return value ?? string.Empty;

            return Regex.Replace(value, "<.*?>", string.Empty);
        }

        /// <summary>
        /// Preveri, ali string vsebuje samo številke
        /// </summary>
        public static bool IsNumeric(this string value)
        {
            return !value.IsNullOrEmpty() && value.All(char.IsDigit);
        }

        /// <summary>
        /// Preveri, ali je string veljaven email
        /// </summary>
        public static bool IsValidEmail(this string value)
        {
            if (value.IsNullOrEmpty())
                return false;

            return Regex.IsMatch(value, AppConstants.RegexPatterns.EMAIL);
        }

        /// <summary>
        /// Preveri, ali je string veljaven ISBN
        /// </summary>
        public static bool IsValidISBN(this string value)
        {
            if (value.IsNullOrEmpty())
                return false;

            return Regex.IsMatch(value, AppConstants.RegexPatterns.ISBN);
        }

        /// <summary>
        /// Escapa string za uporabo v regex
        /// </summary>
        public static string EscapeRegex(this string value)
        {
            return Regex.Escape(value ?? string.Empty);
        }

        /// <summary>
        /// Odstrani diakritike (šumniki)
        /// </summary>
        public static string RemoveDiacritics(this string value)
        {
            if (value.IsNullOrEmpty())
                return value ?? string.Empty;

            var normalizedString = value.Normalize(NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }

    public static class DateTimeExtensions
    {
        /// <summary>
        /// Formatira datum v slovenskem formatu
        /// </summary>
        public static string ToSlovenianFormat(this DateTime dateTime)
        {
            return dateTime.ToString(AppConstants.DateFormats.DISPLAY_DATE);
        }

        /// <summary>
        /// Formatira datum in čas v slovenskem formatu
        /// </summary>
        public static string ToSlovenianDateTimeFormat(this DateTime dateTime)
        {
            return dateTime.ToString(AppConstants.DateFormats.DISPLAY_DATETIME);
        }

        /// <summary>
        /// Formatira datum za API klic
        /// </summary>
        public static string ToApiFormat(this DateTime dateTime)
        {
            return dateTime.ToString(AppConstants.DateFormats.API_DATE);
        }

        /// <summary>
        /// Vrne relativni čas (npr. "pred 2 minutama")
        /// </summary>
        public static string ToRelativeTime(this DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalDays >= 365)
                return $"pred {(int)(timeSpan.TotalDays / 365)} let";
            if (timeSpan.TotalDays >= 30)
                return $"pred {(int)(timeSpan.TotalDays / 30)} meseci";
            if (timeSpan.TotalDays >= 1)
                return $"pred {(int)timeSpan.TotalDays} dnevi";
            if (timeSpan.TotalHours >= 1)
                return $"pred {(int)timeSpan.TotalHours} urami";
            if (timeSpan.TotalMinutes >= 1)
                return $"pred {(int)timeSpan.TotalMinutes} minutami";

            return "pravkar";
        }

        /// <summary>
        /// Preveri, ali je datum v preteklosti
        /// </summary>
        public static bool IsInPast(this DateTime dateTime)
        {
            return dateTime < DateTime.Now;
        }

        /// <summary>
        /// Preveri, ali je datum v prihodnosti
        /// </summary>
        public static bool IsInFuture(this DateTime dateTime)
        {
            return dateTime > DateTime.Now;
        }

        /// <summary>
        /// Vrne starost v letih
        /// </summary>
        public static int CalculateAge(this DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
                age--;

            return age;
        }
    }

    public static class CollectionExtensions
    {
        /// <summary>
        /// Preveri, ali je kolekcija null ali prazna
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T>? collection)
        {
            return collection == null || !collection.Any();
        }

        /// <summary>
        /// Izvršuje dejanje na vsakem elementu kolekcije
        /// </summary>
        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            foreach (var item in collection)
            {
                action(item);
            }
        }

        /// <summary>
        /// Razdeli kolekcijo na manjše skupine določene velikosti
        /// </summary>
        public static IEnumerable<IEnumerable<T>> Chunk<T>(this IEnumerable<T> collection, int size)
        {
            var list = collection.ToList();
            for (int i = 0; i < list.Count; i += size)
            {
                yield return list.Skip(i).Take(size);
            }
        }

        /// <summary>
        /// Vrne naključni element iz kolekcije
        /// </summary>
        public static T? GetRandomElement<T>(this IEnumerable<T> collection)
        {
            var list = collection.ToList();
            if (!list.Any())
                return default;

            var random = new Random();
            return list[random.Next(list.Count)];
        }

        /// <summary>
        /// Odstrani duplikate na podlagi ključa
        /// </summary>
        public static IEnumerable<T> DistinctBy<T, TKey>(this IEnumerable<T> collection, Func<T, TKey> keySelector)
        {
            var seenKeys = new HashSet<TKey>();
            return collection.Where(element => seenKeys.Add(keySelector(element)));
        }
    }

    public static class TaskExtensions
    {
        /// <summary>
        /// Izvršuje Task z timeout-om
        /// </summary>
        public static async Task<T> TimeoutAfter<T>(this Task<T> task, TimeSpan timeout)
        {
            using var timeoutCancellationTokenSource = new CancellationTokenSource();
            var completedTask = await Task.WhenAny(task, Task.Delay(timeout, timeoutCancellationTokenSource.Token));

            if (completedTask == task)
            {
                timeoutCancellationTokenSource.Cancel();
                return await task;
            }
            else
            {
                throw new TimeoutException($"Task timed out after {timeout}");
            }
        }

        /// <summary>
        /// Fire-and-forget Task execution z error handling
        /// </summary>
        public static void SafeFireAndForget(this Task task, Action<Exception>? onException = null)
        {
            task.ContinueWith(t =>
            {
                if (t.IsFaulted && t.Exception != null)
                {
                    onException?.Invoke(t.Exception);
                }
            }, TaskContinuationOptions.OnlyOnFaulted);
        }
    }

    public static class ColorExtensions
    {
        /// <summary>
        /// Spremeni prosojnost barve
        /// </summary>
        public static Color WithAlpha(this Color color, float alpha)
        {
            return color.WithAlpha(Math.Clamp(alpha, 0f, 1f));
        }

        /// <summary>
        /// Pretvori barvo v hex string
        /// </summary>
        public static string ToHex(this Color color)
        {
            var red = (int)(color.Red * 255);
            var green = (int)(color.Green * 255);
            var blue = (int)(color.Blue * 255);
            var alpha = (int)(color.Alpha * 255);

            return $"#{alpha:X2}{red:X2}{green:X2}{blue:X2}";
        }

        /// <summary>
        /// Ustvari barvo iz hex stringa
        /// </summary>
        public static Color FromHex(string hex)
        {
            if (hex.StartsWith("#"))
                hex = hex.Substring(1);

            if (hex.Length == 6)
                hex = "FF" + hex; // Add alpha if missing

            if (hex.Length != 8)
                throw new ArgumentException("Invalid hex color format");

            var alpha = Convert.ToByte(hex.Substring(0, 2), 16) / 255f;
            var red = Convert.ToByte(hex.Substring(2, 2), 16) / 255f;
            var green = Convert.ToByte(hex.Substring(4, 2), 16) / 255f;
            var blue = Convert.ToByte(hex.Substring(6, 2), 16) / 255f;

            return Color.FromRgba(red, green, blue, alpha);
        }
    }

    public static class ViewExtensions
    {
        /// <summary>
        /// Nastavi vidnost View-a
        /// </summary>
        public static void SetVisible(this View view, bool isVisible)
        {
            view.IsVisible = isVisible;
        }

        /// <summary>
        /// Fade in animacija
        /// </summary>
        public static async Task FadeInAsync(this VisualElement view, uint duration = 250)
        {
            view.Opacity = 0;
            view.IsVisible = true;
            await view.FadeTo(1, duration);
        }

        /// <summary>
        /// Fade out animacija
        /// </summary>
        public static async Task FadeOutAsync(this VisualElement view, uint duration = 250)
        {
            await view.FadeTo(0, duration);
            view.IsVisible = false;
        }

        /// <summary>
        /// Scale animacija
        /// </summary>
        public static async Task ScaleToAsync(this VisualElement view, double scale, uint duration = 250)
        {
            await view.ScaleTo(scale, duration);
        }

        /// <summary>
        /// Bounce animacija
        /// </summary>
        public static async Task BounceAsync(this VisualElement view)
        {
            await view.ScaleTo(1.1, 100);
            await view.ScaleTo(1, 100);
        }
    }

    public static class NavigationExtensions
    {
        /// <summary>
        /// Navigate z error handling
        /// </summary>
        public static async Task SafeNavigateAsync(this Shell shell, string route, IDictionary<string, object>? parameters = null)
        {
            try
            {
                if (parameters != null)
                    await shell.GoToAsync(route, parameters);
                else
                    await shell.GoToAsync(route);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Navigation error: {ex.Message}");
            }
        }

        /// <summary>
        /// Navigate back z error handling
        /// </summary>
        public static async Task SafeGoBackAsync(this Shell shell)
        {
            try
            {
                await shell.GoToAsync("..");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Navigation back error: {ex.Message}");
            }
        }
    }

    public static class HttpResponseExtensions
    {
        /// <summary>
        /// Preveri, ali je API response uspešen
        /// </summary>
        public static bool IsSuccessful(this HttpResponseMessage response)
        {
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Pridobi error sporočilo iz response-a
        /// </summary>
        public static async Task<string> GetErrorMessageAsync(this HttpResponseMessage response)
        {
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                return string.IsNullOrEmpty(content) ? response.ReasonPhrase ?? "Unknown error" : content;
            }
            catch
            {
                return response.ReasonPhrase ?? "Unknown error";
            }
        }
    }

    public static class ValidationExtensions
    {
        /// <summary>
        /// Validira, ali je vrednost v določenem razponu
        /// </summary>
        public static bool IsInRange<T>(this T value, T min, T max) where T : IComparable<T>
        {
            return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
        }

        /// <summary>
        /// Validira, ali je string veljaven za določeno regex
        /// </summary>
        public static bool MatchesPattern(this string value, string pattern)
        {
            if (value.IsNullOrEmpty())
                return false;

            return Regex.IsMatch(value, pattern);
        }
    }
}