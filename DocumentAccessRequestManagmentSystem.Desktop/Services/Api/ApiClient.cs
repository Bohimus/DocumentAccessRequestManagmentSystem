using System.Net.Http;
using System.Net.Http.Json;

namespace DocumentAccessRequestManagmentSystem.Desktop.Services.Api;

public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<T?> GetAsync<T>(string uri)
    {
        return await _httpClient.GetFromJsonAsync<T>(uri);
    }

    public async Task<bool> PostAsync<T>(string uri, T obj)
    {
        var response = await _httpClient.PostAsJsonAsync<T>(uri, obj);
        return response.IsSuccessStatusCode;
    }
}
