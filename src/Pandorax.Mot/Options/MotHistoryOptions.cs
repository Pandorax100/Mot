namespace Pandorax.Mot.Options;

/// <summary>
/// Configuration values used to authenticate with and call the MOT History API.
/// </summary>
public class MotHistoryOptions
{
    /// <summary>
    /// The OAuth client ID.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// The OAuth client secret.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// The API key sent in the X-API-Key request header.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The OAuth token endpoint URL.
    /// </summary>
    public string TokenUrl { get; set; } = string.Empty;

    /// <summary>
    /// The OAuth scope used when requesting bearer tokens.
    /// </summary>
    /// <remarks>
    /// Defaults to <see cref="MotHistoryConstants.DefaultScopeUrl"/>.
    /// </remarks>
    public string Scope { get; set; } = MotHistoryConstants.DefaultScopeUrl;
}
