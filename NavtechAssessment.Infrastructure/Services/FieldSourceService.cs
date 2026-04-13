using System.Text.Json;
using NavtechAssessment.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace NavtechAssessment.Infrastructure.Services;

public class FieldSourceService : IFieldSourceService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public FieldSourceService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["ExternalSources:BaseUrl"]
            ?? throw new ArgumentNullException("ExternalSources:BaseUrl is not configured");
    }

    /// <summary>
    /// used to fecth the data from mock api
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    public async Task<IEnumerable<string>> GetDefaultFieldsAsync(string entityName)
    {
        var url = $"{_baseUrl}/api/v1/fields/default/{entityName}";
        return await FetchFieldsAsync(url);
    }

    /// <summary>
    /// used to fetch the date from the mock api
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    public async Task<IEnumerable<string>> GetCustomFieldsAsync(string entityName)
    {
        var url = $"{_baseUrl}/api/v1/fields/custom/{entityName}";
        return await FetchFieldsAsync(url);
    }

    /// <summary>
    /// extension method to connect with mock api
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    private async Task<IEnumerable<string>> FetchFieldsAsync(string url)
    {
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<IEnumerable<string>>(content)
            ?? Enumerable.Empty<string>();
    }
}