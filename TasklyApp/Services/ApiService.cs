using System.Net;
using System.Text;
using System.Text.Json;
using TasklyApp.Models;

namespace TasklyApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://todo-list.dcism.org";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async Task<(bool Success, string Message)> SignUpAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string confirmPassword)
    {
        try
        {
            var payload = new
            {
                first_name = firstName,
                last_name = lastName,
                email = email,
                password = password,
                confirm_password = confirmPassword
            };

            string json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await _httpClient.PostAsync("/signup_action.php", content);
            string responseBody = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<SignUpResponse>(responseBody, JsonOptions);

            if (result == null)
                return (false, "Could not read server response.");

            return (result.status == 200, result.message);
        }
        catch (Exception ex)
        {
            return (false, $"Network error: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message, UserSession? User)> SignInAsync(
        string email,
        string password)
    {
        try
        {
            string url =
                $"/signin_action.php?email={WebUtility.UrlEncode(email)}&password={WebUtility.UrlEncode(password)}";

            using HttpResponseMessage response = await _httpClient.GetAsync(url);
            string responseBody = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<SignInResponse>(responseBody, JsonOptions);

            if (result == null)
                return (false, "Could not read server response.", null);

            return (result.status == 200, result.message, result.data);
        }
        catch (Exception ex)
        {
            return (false, $"Network error: {ex.Message}", null);
        }
    }
}