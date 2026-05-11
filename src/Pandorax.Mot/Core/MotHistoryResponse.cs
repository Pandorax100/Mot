using System.Net;
using Pandorax.Mot.Models;

namespace Pandorax.Mot.Core;

/// <summary>
/// Wraps a MOT History API HTTP response.
/// </summary>
/// <typeparam name="T">The expected successful response body type.</typeparam>
public class MotHistoryResponse<T>(
    T? value,
    ErrorResponse? error,
    string rawJson,
    bool isSuccess,
    HttpStatusCode statusCode)
{
    /// <summary>
    /// Whether the HTTP response status code was successful.
    /// </summary>
    public bool IsSuccess { get; } = isSuccess;

    /// <summary>
    /// The deserialized successful response body, when available.
    /// </summary>
    public T? Value { get; } = value;

    /// <summary>
    /// The deserialized API error response, when available.
    /// </summary>
    public ErrorResponse? Error { get; } = error;

    /// <summary>
    /// The raw JSON response body.
    /// </summary>
    public string? RawJson { get; } = rawJson;

    /// <summary>
    /// The HTTP status code returned by the API.
    /// </summary>
    public HttpStatusCode StatusCode { get; } = statusCode;
}
