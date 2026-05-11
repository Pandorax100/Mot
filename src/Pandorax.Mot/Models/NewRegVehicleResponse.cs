using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Vehicle data for a newly registered vehicle without MOT history.
/// </summary>
public sealed class NewRegVehicleResponse
{
    /// <summary>
    /// The registration number of the vehicle.
    /// </summary>
    [JsonPropertyName("registration")]
    public string? Registration { get; set; }

    /// <summary>
    /// The vehicle make.
    /// </summary>
    [JsonPropertyName("make")]
    public string? Make { get; set; }

    /// <summary>
    /// The vehicle model.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// The year the vehicle was manufactured.
    /// </summary>
    [JsonPropertyName("manufactureYear")]
    public string? ManufactureYear { get; set; }

    /// <summary>
    /// The type of fuel the vehicle uses.
    /// </summary>
    [JsonPropertyName("fuelType")]
    public string? FuelType { get; set; }

    /// <summary>
    /// The primary paint colour of the vehicle.
    /// </summary>
    [JsonPropertyName("primaryColour")]
    public string? PrimaryColour { get; set; }

    /// <summary>
    /// The date the vehicle was first registered.
    /// </summary>
    [JsonPropertyName("registrationDate")]
    public DateOnly? RegistrationDate { get; set; }

    /// <summary>
    /// The date the vehicle was manufactured.
    /// </summary>
    [JsonPropertyName("manufactureDate")]
    public DateOnly? ManufactureDate { get; set; }

    /// <summary>
    /// The date the first MOT test is due.
    /// </summary>
    [JsonPropertyName("motTestDueDate")]
    public DateOnly? MotTestDueDate { get; set; }

    /// <summary>
    /// The outstanding recall status returned by the DVSA Recalls service.
    /// </summary>
    [JsonPropertyName("hasOutstandingRecall")]
    public string HasOutstandingRecall { get; set; } = string.Empty;
}
