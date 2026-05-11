using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Response body returned after renewing MOT History API credentials.
/// </summary>
public sealed class RenewCredentialsResponse
{
    /// <summary>
    /// The renewed OAuth client secret.
    /// </summary>
    [JsonPropertyName("clientSecret")]
    public string ClientSecret { get; set; } = string.Empty;
}
