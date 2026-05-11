using System.Text.Json.Serialization;

namespace Pandorax.Mot.Models;

/// <summary>
/// Vehicle data for vehicles with at least one MOT or annual test.
/// </summary>
public sealed class VehicleWithMotResponse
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
    /// The date the vehicle was first used in Great Britain, Northern Ireland, or abroad.
    /// </summary>
    [JsonPropertyName("firstUsedDate")]
    public DateOnly? FirstUsedDate { get; set; }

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
    /// The engine cylinder capacity in cubic centimetres.
    /// </summary>
    [JsonPropertyName("engineSize")]
    public string? EngineSize { get; set; }

    /// <summary>
    /// The outstanding recall status returned by the DVSA Recalls service.
    /// </summary>
    [JsonPropertyName("hasOutstandingRecall")]
    public string HasOutstandingRecall { get; set; } = string.Empty;

    /// <summary>
    /// The MOT or annual test history for the vehicle.
    /// </summary>
    [JsonPropertyName("motTests")]
    public List<MotTestResponse> MotTests { get; set; } = [];
}
