using System.Net.Http.Headers;
using Blazored.LocalStorage;

namespace TaskTracker.Client.Services;

public class AuthHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public AuthHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    private async Task AddAuthHeaderAsync()
    {
        var token = await _localStorage.GetItemAsStringAsync("authToken");
        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        await AddAuthHeaderAsync();
        return await _httpClient.GetAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
    {
        await AddAuthHeaderAsync();
        return await _httpClient.PostAsJsonAsync(url, data);
    }

    public async Task<HttpResponseMessage> PutAsync<T>(string url, T data)
    {
        await AddAuthHeaderAsync();
        return await _httpClient.PutAsJsonAsync(url, data);
    }

    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        await AddAuthHeaderAsync();
        return await _httpClient.DeleteAsync(url);
    }
}
