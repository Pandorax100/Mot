using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// File metadata returned by the MOT History bulk download endpoint.
/// </summary>
public sealed class FileResponse
{
    /// <summary>
    /// The filename of the downloadable file.
    /// </summary>
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    /// <summary>
    /// The presigned download URL for the file.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public string DownloadUrl { get; set; } = string.Empty;

    /// <summary>
    /// The file size in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public decimal FileSize { get; set; }

    /// <summary>
    /// The date the file was created.
    /// </summary>
    [JsonPropertyName("fileCreatedOn")]
    public DateOnly FileCreatedOn { get; set; }
}
