using System.Text.Json.Serialization;
using Pandorax.Mot.Serialization.Converters;

namespace Pandorax.Mot.Models;

/// <summary>
/// Represents the response from a vehicle lookup by registration or VIN.
/// </summary>
/// <remarks>
/// The MOT History API returns either a vehicle with MOT history or a newly registered vehicle.
/// </remarks>
[JsonConverter(typeof(VehicleLookupResponseConverter))]
public sealed class VehicleLookupResponse
{
    private VehicleLookupResponse(VehicleWithMotResponse? vehicleWithMot, NewRegVehicleResponse? newRegistration)
    {
        VehicleWithMot = vehicleWithMot;
        NewRegistration = newRegistration;
    }

    /// <summary>
    /// The vehicle response when the lookup returned MOT or annual test history.
    /// </summary>
    public VehicleWithMotResponse? VehicleWithMot { get; }

    /// <summary>
    /// The vehicle response when the lookup returned a newly registered vehicle without MOT history.
    /// </summary>
    public NewRegVehicleResponse? NewRegistration { get; }

    /// <summary>
    /// Whether the response contains MOT or annual test history.
    /// </summary>
    public bool IsVehicleWithMot => VehicleWithMot is not null;

    /// <summary>
    /// Whether the response contains newly registered vehicle data.
    /// </summary>
    public bool IsNewRegistration => NewRegistration is not null;

    /// <summary>
    /// Creates a lookup response for a vehicle with MOT or annual test history.
    /// </summary>
    /// <param name="vehicle">The vehicle with MOT or annual test history.</param>
    /// <returns>A vehicle lookup response containing MOT or annual test history.</returns>
    public static VehicleLookupResponse FromVehicleWithMot(VehicleWithMotResponse vehicle)
    {
        return new VehicleLookupResponse(vehicle, null);
    }

    /// <summary>
    /// Creates a lookup response for a newly registered vehicle.
    /// </summary>
    /// <param name="vehicle">The newly registered vehicle response.</param>
    /// <returns>A vehicle lookup response containing newly registered vehicle data.</returns>
    public static VehicleLookupResponse FromNewRegistration(NewRegVehicleResponse vehicle)
    {
        return new VehicleLookupResponse(null, vehicle);
    }
}
