using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PhotoBoothsWeb.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ILogger<ApiService> _logger;

        public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
            };
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var response = await _httpClient.GetAsync(normalizedEndpoint);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<T>(json, _jsonOptions);
                }

                _logger.LogWarning("GET request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during GET request to {Endpoint}", endpoint);
                return default;
            }
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(normalizedEndpoint, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TResponse>(responseJson, _jsonOptions);
                }

                _logger.LogWarning("POST request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during POST request to {Endpoint}", endpoint);
                return default;
            }
        }

        public async Task<bool> PostAsync<TRequest>(string endpoint, TRequest data)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(normalizedEndpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("POST request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during POST request to {Endpoint}", endpoint);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var response = await _httpClient.DeleteAsync(normalizedEndpoint);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("DELETE request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during DELETE request to {Endpoint}", endpoint);
                return false;
            }
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync(normalizedEndpoint, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TResponse>(responseJson, _jsonOptions);
                }

                _logger.LogWarning("PUT request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during PUT request to {Endpoint}", endpoint);
                return default;
            }
        }

        public async Task<bool> PutAsync<TRequest>(string endpoint, TRequest data)
        {
            try
            {
                var normalizedEndpoint = NormalizeEndpoint(endpoint);
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync(normalizedEndpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("PUT request to {Endpoint} failed with status code {StatusCode}", normalizedEndpoint, response.StatusCode);
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during PUT request to {Endpoint}", endpoint);
                return false;
            }
        }

        private static string NormalizeEndpoint(string endpoint)
        {
            return endpoint.StartsWith('/') ? endpoint[1..] : endpoint;
        }
    }
}