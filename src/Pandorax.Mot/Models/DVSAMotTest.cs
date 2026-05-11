using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// MOT test result data from DVSA.
/// </summary>
public sealed class DVSAMotTest
{
    /// <summary>
    /// The registration number of the vehicle at the time of the test.
    /// </summary>
    [JsonPropertyName("registrationAtTimeOfTest")]
    public string? RegistrationAtTimeOfTest { get; set; }

    /// <summary>
    /// The date and time the test was completed.
    /// </summary>
    [JsonPropertyName("completedDate")]
    public DateTimeOffset CompletedDate { get; set; }

    /// <summary>
    /// The result of the MOT test.
    /// </summary>
    [JsonPropertyName("testResult")]
    public string TestResult { get; set; } = string.Empty;

    /// <summary>
    /// The date the MOT test expires.
    /// </summary>
    [JsonPropertyName("expiryDate")]
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>
    /// The odometer reading, if one was read.
    /// </summary>
    [JsonPropertyName("odometerValue")]
    public string? OdometerValue { get; set; }

    /// <summary>
    /// The odometer unit.
    /// </summary>
    [JsonPropertyName("odometerUnit")]
    public string? OdometerUnit { get; set; }

    /// <summary>
    /// Whether the odometer was read during the test.
    /// </summary>
    [JsonPropertyName("odometerResultType")]
    public string OdometerResultType { get; set; } = string.Empty;

    /// <summary>
    /// The MOT test number.
    /// </summary>
    [JsonPropertyName("motTestNumber")]
    public string? MotTestNumber { get; set; }

    /// <summary>
    /// The source of the test data.
    /// </summary>
    [JsonPropertyName("dataSource")]
    public string DataSource { get; set; } = string.Empty;

    /// <summary>
    /// The defects found during the MOT test.
    /// </summary>
    [JsonPropertyName("defects")]
    public List<Defect>? Defects { get; set; }
}
