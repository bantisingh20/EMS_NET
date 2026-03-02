using EMS_MVC.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json; 

namespace EMS_MVC.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AuthService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"]!;
        }

        public async Task<ApiResponse<string>?> LoginAsync(string username, string password)
        {
            try
            {
                var payload = JsonSerializer.Serialize(new { username, password });
                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/api/auth/login", content);
                var json = await response.Content.ReadAsStringAsync();

                // Deserialize directly into ApiResponse<string>
                var result = JsonSerializer.Deserialize<ApiResponse<string>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"LoginAsync error: {ex.Message}");
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while logging in.",
                    Data = null
                };
            }
        }
    }
}
