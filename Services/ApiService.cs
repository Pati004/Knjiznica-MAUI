using System.Text;
using System.Text.Json;
using Knjiznica_MAUI.Models;

namespace Knjiznica_MAUI.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            // Razlièni URL-ji za razliène platforme
            _baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5000/api/"  // Android emulator
                : "https://localhost:7253/api/"; // Desktop/iOS

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };
        }

        // AVTORJI CRUD operacije
        public async Task<List<Avtor>> GetAvtorjiAsync(string? searchTerm = null)
        {
            try
            {
                var url = $"{_baseUrl}avtorji";
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    url += $"?search={Uri.EscapeDataString(searchTerm)}";
                }

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Avtor>>(json, _jsonOptions) ?? new List<Avtor>();
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju avtorjev: {ex.Message}", ex);
            }
        }

        public async Task<Avtor> GetAvtorAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}avtorji/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Avtor>(json, _jsonOptions)
                        ?? throw new Exception("Avtor ni bil najden");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju avtorja: {ex.Message}", ex);
            }
        }

        public async Task<Avtor> CreateAvtorAsync(Avtor avtor)
        {
            try
            {
                var json = JsonSerializer.Serialize(avtor, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}avtorji", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Avtor>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri ustvarjanju avtorja");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri dodajanju avtorja: {ex.Message}", ex);
            }
        }

        public async Task<Avtor> UpdateAvtorAsync(int id, Avtor avtor)
        {
            try
            {
                var json = JsonSerializer.Serialize(avtor, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_baseUrl}avtorji/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Avtor>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri posodabljanju avtorja");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri posodabljanju avtorja: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAvtorAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}avtorji/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri brisanju avtorja: {ex.Message}", ex);
            }
        }

        // KATEGORIJE CRUD operacije
        public async Task<List<Kategorija>> GetKategorijeAsync(string? searchTerm = null)
        {
            try
            {
                var url = $"{_baseUrl}kategorije";
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    url += $"?search={Uri.EscapeDataString(searchTerm)}";
                }

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Kategorija>>(json, _jsonOptions) ?? new List<Kategorija>();
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju kategorij: {ex.Message}", ex);
            }
        }

        public async Task<Kategorija> GetKategorijaAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}kategorije/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Kategorija>(json, _jsonOptions)
                        ?? throw new Exception("Kategorija ni bila najdena");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju kategorije: {ex.Message}", ex);
            }
        }

        public async Task<Kategorija> CreateKategorijaAsync(Kategorija kategorija)
        {
            try
            {
                var json = JsonSerializer.Serialize(kategorija, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}kategorije", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Kategorija>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri ustvarjanju kategorije");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri dodajanju kategorije: {ex.Message}", ex);
            }
        }

        public async Task<Kategorija> UpdateKategorijaAsync(int id, Kategorija kategorija)
        {
            try
            {
                var json = JsonSerializer.Serialize(kategorija, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_baseUrl}kategorije/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Kategorija>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri posodabljanju kategorije");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri posodabljanju kategorije: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteKategorijaAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}kategorije/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri brisanju kategorije: {ex.Message}", ex);
            }
        }

        // KNJIGE CRUD operacije
        public async Task<List<Knjiga>> GetKnjigeAsync(string? searchTerm = null)
        {
            try
            {
                var url = $"{_baseUrl}knjige";
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    url += $"?search={Uri.EscapeDataString(searchTerm)}";
                }

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Knjiga>>(json, _jsonOptions) ?? new List<Knjiga>();
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju knjig: {ex.Message}", ex);
            }
        }

        public async Task<Knjiga> GetKnjigaAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}knjige/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Knjiga>(json, _jsonOptions)
                        ?? throw new Exception("Knjiga ni bila najdena");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju knjige: {ex.Message}", ex);
            }
        }

        public async Task<Knjiga> CreateKnjigaAsync(Knjiga knjiga)
        {
            try
            {
                var json = JsonSerializer.Serialize(knjiga, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}knjige", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Knjiga>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri ustvarjanju knjige");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri dodajanju knjige: {ex.Message}", ex);
            }
        }

        public async Task<Knjiga> UpdateKnjigaAsync(int id, Knjiga knjiga)
        {
            try
            {
                var json = JsonSerializer.Serialize(knjiga, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_baseUrl}knjige/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Knjiga>(responseJson, _jsonOptions)
                        ?? throw new Exception("Napaka pri posodabljanju knjige");
                }

                throw new HttpRequestException($"API napaka: {response.StatusCode} - {response.ReasonPhrase}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri posodabljanju knjige: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteKnjigaAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}knjige/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri brisanju knjige: {ex.Message}", ex);
            }
        }

        // Dodatne metode za statistike
        public async Task<int> GetTotalAvtorjiCountAsync()
        {
            try
            {
                var avtorji = await GetAvtorjiAsync();
                return avtorji.Count;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju števila avtorjev: {ex.Message}", ex);
            }
        }

        public async Task<int> GetTotalKategorijeCountAsync()
        {
            try
            {
                var kategorije = await GetKategorijeAsync();
                return kategorije.Count;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju števila kategorij: {ex.Message}", ex);
            }
        }

        public async Task<int> GetTotalKnjigeCountAsync()
        {
            try
            {
                var knjige = await GetKnjigeAsync();
                return knjige.Count;
            }
            catch (Exception ex)
            {
                throw new Exception($"Napaka pri pridobivanju števila knjig: {ex.Message}", ex);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}