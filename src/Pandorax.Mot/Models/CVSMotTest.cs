using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// MOT or annual test result data from CVS.
/// </summary>
public sealed class CVSMotTest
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
    public DateTimeOffset? CompletedDate { get; set; }

    /// <summary>
    /// The result of the test.
    /// </summary>
    [JsonPropertyName("testResult")]
    public string TestResult { get; set; } = string.Empty;

    /// <summary>
    /// The date the test expires.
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
    /// The test certificate number.
    /// </summary>
    [JsonPropertyName("motTestNumber")]
    public string? MotTestNumber { get; set; }

    /// <summary>
    /// The name of the Authorised Test Facility where the test was conducted.
    /// </summary>
    [JsonPropertyName("location")]
    public string? Location { get; set; }

    /// <summary>
    /// The source of the test data.
    /// </summary>
    [JsonPropertyName("dataSource")]
    public string DataSource { get; set; } = string.Empty;

    /// <summary>
    /// The defects found during the test.
    /// </summary>
    [JsonPropertyName("defects")]
    public List<Defect>? Defects { get; set; }
}
