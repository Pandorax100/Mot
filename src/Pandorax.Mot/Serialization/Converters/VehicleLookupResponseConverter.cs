using System.Text.Json;
using System.Text.Json.Serialization;
using Pandorax.Mot.Models;

namespace Pandorax.Mot.Serialization.Converters;

/// <summary>
/// Converts vehicle lookup API responses into <see cref="VehicleLookupResponse"/> values.
/// </summary>
public sealed class VehicleLookupResponseConverter : JsonConverter<VehicleLookupResponse>
{
    /// <inheritdoc />
    public override VehicleLookupResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument document = JsonDocument.ParseValue(ref reader);
        string rawJson = document.RootElement.GetRawText();

        if (document.RootElement.TryGetProperty("motTests", out _))
        {
            VehicleWithMotResponse vehicle = Deserialize<VehicleWithMotResponse>(rawJson, options);

            return VehicleLookupResponse.FromVehicleWithMot(vehicle);
        }

        NewRegVehicleResponse newRegistration = Deserialize<NewRegVehicleResponse>(rawJson, options);

        return VehicleLookupResponse.FromNewRegistration(newRegistration);
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, VehicleLookupResponse value, JsonSerializerOptions options)
    {
        if (value.VehicleWithMot is not null)
        {
            JsonSerializer.Serialize(writer, value.VehicleWithMot, options);
            return;
        }

        if (value.NewRegistration is not null)
        {
            JsonSerializer.Serialize(writer, value.NewRegistration, options);
            return;
        }

        writer.WriteNullValue();
    }

    private static T Deserialize<T>(string rawJson, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<T>(rawJson, options)
            ?? throw new JsonException($"Unable to deserialize {typeof(T).Name}.");
    }
}
