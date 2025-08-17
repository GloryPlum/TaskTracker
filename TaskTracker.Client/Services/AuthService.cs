using Blazored.LocalStorage;
using System.Net.Http.Json;
using TaskTracker.Shared.DTOs;

namespace TaskTracker.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<bool> RegisterAsync(UserRegisterDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> LoginAsync(UserLoginDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto);
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (result?.Token is not null)
        {
            await _localStorage.SetItemAsStringAsync("authToken", result.Token);
            return true;
        }
        return false;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
    }

    private class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}

