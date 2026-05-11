using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pandorax.Mot.Core;
using Pandorax.Mot.Models;
using Pandorax.Mot.Options;
using Pandorax.Mot.Serialization;

namespace Pandorax.Mot.Services;

/// <summary>
/// Sends authenticated HTTP requests to the MOT History API.
/// </summary>
public class MotHistoryHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MotHistoryHttpClient> _logger;
    private readonly MotHistoryOptions _options;
    private readonly JsonSerializerOptions _jsonSerializerOptions = MotHistoryJsonSerializerOptions.JsonSerializerOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="MotHistoryHttpClient"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="options">The configured MOT History API options.</param>
    /// <param name="logger">The logger for diagnostic messages.</param>
    public MotHistoryHttpClient(HttpClient httpClient, IOptions<MotHistoryOptions> options, ILogger<MotHistoryHttpClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _options = options.Value;
        _httpClient.BaseAddress = new Uri(MotHistoryConstants.DefaultBaseApiUrl);
        _httpClient.DefaultRequestHeaders.Add("X-API-Key", _options.ApiKey);
    }

    /// <summary>
    /// Sends a GET request to the specified API-relative URL.
    /// </summary>
    /// <typeparam name="TResponse">The expected successful response body type.</typeparam>
    /// <param name="url">The API-relative URL.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The parsed response and HTTP metadata returned by the API.</returns>
    public async Task<MotHistoryResponse<TResponse>> GetAsync<TResponse>(
        string url,
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, url);

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);

        return await HandleResponse<TResponse>(response);
    }

    /// <summary>
    /// Sends a PUT request to the specified API-relative URL.
    /// </summary>
    /// <typeparam name="TRequest">The request body type.</typeparam>
    /// <typeparam name="TResponse">The expected successful response body type.</typeparam>
    /// <param name="url">The API-relative URL.</param>
    /// <param name="body">The request body to serialize as JSON.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>The parsed response and HTTP metadata returned by the API.</returns>
    public async Task<MotHistoryResponse<TResponse>> PutAsync<TRequest, TResponse>(
        string url,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        string json = JsonSerializer.Serialize(body, _jsonSerializerOptions);
        using HttpRequestMessage request = new(HttpMethod.Put, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };

        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);

        return await HandleResponse<TResponse>(response);
    }

    private async Task<MotHistoryResponse<TResponse>> HandleResponse<TResponse>(HttpResponseMessage response)
    {
        string rawJson = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            TResponse? jsonResult = JsonSerializer.Deserialize<TResponse>(rawJson, _jsonSerializerOptions);

            return new MotHistoryResponse<TResponse>(
                jsonResult,
                null,
                rawJson,
                true,
                response.StatusCode);
        }
        else
        {
            ErrorResponse? error = DeserializeError(rawJson);

            return new MotHistoryResponse<TResponse>(default, error, rawJson, false, response.StatusCode);
        }
    }

    private ErrorResponse? DeserializeError(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ErrorResponse>(rawJson, _jsonSerializerOptions);
        }
        catch (JsonException exception)
        {
            _logger.LogDebug(exception, "Unable to deserialize MOT History API error response.");

            return null;
        }
    }
}
