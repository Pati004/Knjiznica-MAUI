using System.Text.Json;
using System.Text;
using Knjiznica_MAUI.Models;
using Knjiznica_MAUI.Constants;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Collections.Generic;

namespace Knjiznica_MAUI.Helpers
{
    public static class DataHelper
    {
        private static readonly ILogger _logger =
            Application.Current?.Handler?.MauiContext?.Services?.GetService<ILogger<DataHelper>>()
            ?? NullLogger<DataHelper>.Instance;

        /// <summary>
        /// Sortira seznam avtorjev po določenem atributu
        /// </summary>
        public static IEnumerable<Avtor> SortAvtorji(IEnumerable<Avtor> avtorji, string sortBy, bool ascending = true)
        {
            try
            {
                var query = sortBy switch
                {
                    AppConstants.SortOptions.Avtor.IME => ascending ?
                        avtorji.OrderBy(a => a.Ime) :
                        avtorji.OrderByDescending(a => a.Ime),
                    AppConstants.SortOptions.Avtor.PRIIMEK => ascending ?
                        avtorji.OrderBy(a => a.Priimek) :
                        avtorji.OrderByDescending(a => a.Priimek),
                    AppConstants.SortOptions.Avtor.EMAIL => ascending ?
                        avtorji.OrderBy(a => a.Email) :
                        avtorji.OrderByDescending(a => a.Email),
                    AppConstants.SortOptions.Avtor.DATUM_ROJSTVA => ascending ?
                        avtorji.OrderBy(a => a.DatumRojstva) :
                        avtorji.OrderByDescending(a => a.DatumRojstva),
                    _ => avtorji.OrderBy(a => a.Ime)
                };

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri sortiranju avtorjev po {sortBy}");
                return avtorji;
            }
        }

        /// <summary>
        /// Sortira seznam kategorij po določenem atributu
        /// </summary>
        public static IEnumerable<Kategorija> SortKategorije(IEnumerable<Kategorija> kategorije, string sortBy, bool ascending = true)
        {
            try
            {
                var query = sortBy switch
                {
                    AppConstants.SortOptions.Kategorija.IME => ascending ?
                        kategorije.OrderBy(k => k.Ime) :
                        kategorije.OrderByDescending(k => k.Ime),
                    AppConstants.SortOptions.Kategorija.STEVILO_KNJIG => ascending ?
                        kategorije.OrderBy(k => k.SteviloKnjig) :
                        kategorije.OrderByDescending(k => k.SteviloKnjig),
                    _ => kategorije.OrderBy(k => k.Ime)
                };

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri sortiranju kategorij po {sortBy}");
                return kategorije;
            }
        }

        /// <summary>
        /// Sortira seznam knjig po določenem atributu
        /// </summary>
        public static IEnumerable<Knjiga> SortKnjige(IEnumerable<Knjiga> knjige, string sortBy, bool ascending = true)
        {
            try
            {
                var query = sortBy switch
                {
                    AppConstants.SortOptions.Knjiga.NASLOV => ascending ?
                        knjige.OrderBy(k => k.Naslov) :
                        knjige.OrderByDescending(k => k.Naslov),
                    AppConstants.SortOptions.Knjiga.AVTOR => ascending ?
                        knjige.OrderBy(k => k.AvtorIme) :
                        knjige.OrderByDescending(k => k.AvtorIme),
                    AppConstants.SortOptions.Knjiga.KATEGORIJA => ascending ?
                        knjige.OrderBy(k => k.KategorijaIme) :
                        knjige.OrderByDescending(k => k.KategorijaIme),
                    AppConstants.SortOptions.Knjiga.DATUM_IZDAJE => ascending ?
                        knjige.OrderBy(k => k.DatumIzdaje) :
                        knjige.OrderByDescending(k => k.DatumIzdaje),
                    AppConstants.SortOptions.Knjiga.ISBN => ascending ?
                        knjige.OrderBy(k => k.ISBN) :
                        knjige.OrderByDescending(k => k.ISBN),
                    _ => knjige.OrderBy(k => k.Naslov)
                };

                return query.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri sortiranju knjig po {sortBy}");
                return knjige;
            }
        }

        /// <summary>
        /// Filtrira avtorje po iskalnem izrazu
        /// </summary>
        public static IEnumerable<Avtor> FilterAvtorji(IEnumerable<Avtor> avtorji, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return avtorji;

            try
            {
                var lowerSearchTerm = searchTerm.ToLowerInvariant();
                return avtorji.Where(a =>
                    a.SearchText.Contains(lowerSearchTerm) ||
                    a.Ime.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    a.Priimek.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    a.Email.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    (a.Biografija?.ToLowerInvariant().Contains(lowerSearchTerm) ?? false)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri filtriranju avtorjev: {searchTerm}");
                return avtorji;
            }
        }

        /// <summary>
        /// Filtrira kategorije po iskalnem izrazu
        /// </summary>
        public static IEnumerable<Kategorija> FilterKategorije(IEnumerable<Kategorija> kategorije, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return kategorije;

            try
            {
                var lowerSearchTerm = searchTerm.ToLowerInvariant();
                return kategorije.Where(k =>
                    k.SearchText.Contains(lowerSearchTerm) ||
                    k.Ime.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    (k.Opis?.ToLowerInvariant().Contains(lowerSearchTerm) ?? false)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri filtriranju kategorij: {searchTerm}");
                return kategorije;
            }
        }

        /// <summary>
        /// Filtrira knjige po iskalnem izrazu
        /// </summary>
        public static IEnumerable<Knjiga> FilterKnjige(IEnumerable<Knjiga> knjige, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return knjige;

            try
            {
                var lowerSearchTerm = searchTerm.ToLowerInvariant();
                return knjige.Where(k =>
                    k.SearchText.Contains(lowerSearchTerm) ||
                    k.Naslov.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    k.ISBN.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    k.AvtorIme.ToLowerInvariant().Contains(lowerSearchTerm) ||
                    k.KategorijaIme.ToLowerInvariant().Contains(lowerSearchTerm)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri filtriranju knjig: {searchTerm}");
                return knjige;
            }
        }

        /// <summary>
        /// Združi in filtrira vse entitete za globalno iskanje
        /// </summary>
        public static IEnumerable<object> GlobalSearch(
            IEnumerable<Avtor> avtorji,
            IEnumerable<Kategorija> kategorije,
            IEnumerable<Knjiga> knjige,
            string searchTerm)
        {
            var results = new List<object>();

            try
            {
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    results.AddRange(FilterAvtorji(avtorji, searchTerm));
                    results.AddRange(FilterKategorije(kategorije, searchTerm));
                    results.AddRange(FilterKnjige(knjige, searchTerm));
                }

                _logger.LogDebug($"Global search for '{searchTerm}' returned {results.Count} results");
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri globalnem iskanju: {searchTerm}");
                return new List<object>();
            }
        }

        /// <summary>
        /// Paginacija rezultatov
        /// </summary>
        public static IEnumerable<T> Paginate<T>(IEnumerable<T> items, int page, int pageSize)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = AppConstants.UI.MAX_ITEMS_PER_PAGE;

                return items.Skip((page - 1) * pageSize).Take(pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri paginaciji: page={page}, pageSize={pageSize}");
                return items;
            }
        }

        /// <summary>
        /// Serijalizira objekt v JSON
        /// </summary>
        public static string SerializeToJson<T>(T obj, bool indented = false)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = indented,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                return JsonSerializer.Serialize(obj, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri serializaciji v JSON");
                return string.Empty;
            }
        }

        /// <summary>
        /// Deserializira JSON v objekt
        /// </summary>
        public static T? DeserializeFromJson<T>(string json)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(json))
                    return default;

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                return JsonSerializer.Deserialize<T>(json, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri deserializaciji iz JSON");
                return default;
            }
        }

        /// <summary>
        /// Izvozi podatke v CSV format
        /// </summary>
        public static string ExportToCsv<T>(IEnumerable<T> data, string[] headers = null)
        {
            try
            {
                var csv = new StringBuilder();
                var properties = typeof(T).GetProperties();

                // Headers
                if (headers != null)
                {
                    csv.AppendLine(string.Join(",", headers));
                }
                else
                {
                    csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));
                }

                // Data rows
                foreach (var item in data)
                {
                    var values = properties.Select(p =>
                    {
                        var value = p.GetValue(item)?.ToString() ?? "";
                        // Escape commas and quotes
                        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                        {
                            value = $"\"{value.Replace("\"", "\"\"")}\"";
                        }
                        return value;
                    });

                    csv.AppendLine(string.Join(",", values));
                }

                _logger.LogInformation($"Exported {data.Count()} items to CSV");
                return csv.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri izvozu v CSV");
                return string.Empty;
            }
        }

        /// <summary>
        /// Ustvari statistike za avtorje
        /// </summary>
        public static AvtorStatistics GetAvtorStatistics(IEnumerable<Avtor> avtorji)
        {
            try
            {
                var avtorjiList = avtorji.ToList();

                return new AvtorStatistics
                {
                    TotalCount = avtorjiList.Count,
                    AverageAge = avtorjiList.Any() ?
                        avtorjiList.Average(a => DateTime.Now.Year - a.DatumRojstva.Year) : 0,
                    OldestAuthor = avtorjiList.OrderBy(a => a.DatumRojstva).FirstOrDefault(),
                    YoungestAuthor = avtorjiList.OrderByDescending(a => a.DatumRojstva).FirstOrDefault(),
                    MostCommonDomain = avtorjiList
                        .GroupBy(a => a.Email.Split('@').LastOrDefault())
                        .OrderByDescending(g => g.Count())
                        .FirstOrDefault()?.Key ?? "N/A"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri računanju statistik avtorjev");
                return new AvtorStatistics();
            }
        }

        /// <summary>
        /// Ustvari statistike za knjige
        /// </summary>
        public static KnjigaStatistics GetKnjigaStatistics(IEnumerable<Knjiga> knjige)
        {
            try
            {
                var knjigeList = knjige.ToList();

                return new KnjigaStatistics
                {
                    TotalCount = knjigeList.Count,
                    AverageAge = knjigeList.Any() ?
                        knjigeList.Average(k => DateTime.Now.Year - k.DatumIzdaje.Year) : 0,
                    OldestBook = knjigeList.OrderBy(k => k.DatumIzdaje).FirstOrDefault(),
                    NewestBook = knjigeList.OrderByDescending(k => k.DatumIzdaje).FirstOrDefault(),
                    BooksPerDecade = knjigeList
                        .GroupBy(k => (k.DatumIzdaje.Year / 10) * 10)
                        .ToDictionary(g => g.Key, g => g.Count())
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri računanju statistik knjig");
                return new KnjigaStatistics();
            }
        }

        /// <summary>
        /// Formatira velikost datoteke
        /// </summary>
        public static string FormatFileSize(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int counter = 0;
            decimal number = bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number /= 1024;
                counter++;
            }

            return $"{number:n1}{suffixes[counter]}";
        }

        /// <summary>
        /// Formatira časovni interval
        /// </summary>
        public static string FormatTimeSpan(TimeSpan timeSpan)
        {
            if (timeSpan.TotalDays >= 1)
                return $"{timeSpan.Days}d {timeSpan.Hours}h";
            else if (timeSpan.TotalHours >= 1)
                return $"{timeSpan.Hours}h {timeSpan.Minutes}m";
            else if (timeSpan.TotalMinutes >= 1)
                return $"{timeSpan.Minutes}m {timeSpan.Seconds}s";
            else
                return $"{timeSpan.Seconds}s";
        }

        /// <summary>
        /// Generira naključno ISBN kodo
        /// </summary>
        public static string GenerateRandomISBN()
        {
            var random = new Random();
            var isbn = $"978-{random.Next(100, 999):D3}-{random.Next(10, 99):D2}-{random.Next(1000, 9999):D4}";
            return isbn;
        }

        /// <summary>
        /// Kopira lastnosti iz enega objekta v drugega
        /// </summary>
        public static void CopyProperties<T>(T source, T destination) where T : class
        {
            try
            {
                var properties = typeof(T).GetProperties().Where(p => p.CanRead && p.CanWrite);

                foreach (var property in properties)
                {
                    var value = property.GetValue(source);
                    property.SetValue(destination, value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri kopiranju lastnosti");
            }
        }
    }

    public class AvtorStatistics
    {
        public int TotalCount { get; set; }
        public double AverageAge { get; set; }
        public Avtor? OldestAuthor { get; set; }
        public Avtor? YoungestAuthor { get; set; }
        public string MostCommonDomain { get; set; } = string.Empty;
    }

    public class KnjigaStatistics
    {
        public int TotalCount { get; set; }
        public double AverageAge { get; set; }
        public Knjiga? OldestBook { get; set; }
        public Knjiga? NewestBook { get; set; }
        public Dictionary<int, int> BooksPerDecade { get; set; } = new();
    }
}