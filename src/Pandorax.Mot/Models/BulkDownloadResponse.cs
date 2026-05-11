using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// File details returned by the MOT History bulk download endpoint.
/// </summary>
public sealed class BulkDownloadResponse
{
    /// <summary>
    /// The full bulk file details.
    /// </summary>
    [JsonPropertyName("bulk")]
    public List<FileResponse> Bulk { get; set; } = [];

    /// <summary>
    /// The delta file details.
    /// </summary>
    [JsonPropertyName("delta")]
    public List<FileResponse> Delta { get; set; } = [];
}
