using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Request body used to renew MOT History API credentials.
/// </summary>
public sealed class RenewCredentialsRequest
{
    /// <summary>
    /// The existing API key value issued during registration.
    /// </summary>
    [JsonPropertyName("awsApiKeyValue")]
    public string AwsApiKeyValue { get; set; } = string.Empty;

    /// <summary>
    /// The primary contact email address for the account.
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}
