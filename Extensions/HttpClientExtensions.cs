using System.Text.Json;

namespace McpServer.Template.Extensions;

/// <summary>
/// Extension methods for HttpClient to simplify JSON operations
/// </summary>
public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>
    /// Sends a GET request and deserializes the JSON response
    /// </summary>
    /// <typeparam name="T">The type to deserialize to</typeparam>
    /// <param name="httpClient">The HttpClient instance</param>
    /// <param name="uri">The request URI</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The deserialized response</returns>
    public static async Task<T?> GetFromJsonAsync<T>(
        this HttpClient httpClient,
        string uri,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    /// <summary>
    /// Sends a POST request with JSON content and returns the deserialized response
    /// </summary>
    /// <typeparam name="TRequest">The request type</typeparam>
    /// <typeparam name="TResponse">The response type</typeparam>
    /// <param name="httpClient">The HttpClient instance</param>
    /// <param name="uri">The request URI</param>
    /// <param name="request">The request object</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The deserialized response</returns>
    public static async Task<TResponse?> PostAsJsonAsync<TRequest, TResponse>(
        this HttpClient httpClient,
        string uri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(request, JsonOptions);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(uri, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<TResponse>(responseJson, JsonOptions);
    }
}