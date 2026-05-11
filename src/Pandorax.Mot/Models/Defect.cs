using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Defects found during the MOT or annual test.
/// </summary>
public class Defect
{
    /// <summary>
    /// The defect type returned by the API.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The description of the defect.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Whether the defect is dangerous.
    /// </summary>
    [JsonPropertyName("dangerous")]
    public bool? Dangerous { get; set; }
}
