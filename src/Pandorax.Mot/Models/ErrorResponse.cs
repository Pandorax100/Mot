using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Error details returned by the MOT History API.
/// </summary>
public sealed class ErrorResponse
{
    /// <summary>
    /// The API error code.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; set; }

    /// <summary>
    /// The API error message.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The request ID to provide when raising a support request.
    /// </summary>
    [JsonPropertyName("requestId")]
    public string? RequestId { get; set; }
}
