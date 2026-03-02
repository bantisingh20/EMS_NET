using EMS_MVC.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EMS_MVC.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public EmployeeService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _baseUrl = config["ApiSettings:BaseUrl"]!;
        }
         
        public async Task<List<EmployeeViewModel>> GetEmployeesAsync(string token)
        {
            SetAuthHeader(token);
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/employees");
            if (!response.IsSuccessStatusCode) return new List<EmployeeViewModel>();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<List<EmployeeViewModel>>>(json, _jsonOptions);
            return result?.Data ?? new List<EmployeeViewModel>();
        }

        public async Task<EmployeeViewModel?> GetEmployeeAsync(int id, string token)
        {
            SetAuthHeader(token);
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/employees/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<EmployeeViewModel>>(json, _jsonOptions);
            return result?.Data;
        }

        public async Task<(bool success, string message)> CreateEmployeeAsync(EmployeeViewModel employee, string token)
        {
            SetAuthHeader(token);
            var payload = JsonSerializer.Serialize(employee);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/employees", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<EmployeeViewModel>>(json, _jsonOptions);

            return (response.IsSuccessStatusCode, result?.Message ?? "Unknown error");
        }

        public async Task<(bool success, string message)> UpdateEmployeeAsync(EmployeeViewModel employee, string token)
        {
            SetAuthHeader(token);
            var payload = JsonSerializer.Serialize(employee);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_baseUrl}/api/employees/{employee.Id}", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<EmployeeViewModel>>(json, _jsonOptions);

            return (response.IsSuccessStatusCode, result?.Message ?? "Unknown error");
        }

        public async Task<(bool success, string message)> DeleteEmployeeAsync(int id, string token)
        {
            SetAuthHeader(token);
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/api/employees/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<bool>>(json, _jsonOptions);

            return (response.IsSuccessStatusCode, result?.Message ?? "Unknown error");
        }

        private void SetAuthHeader(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
