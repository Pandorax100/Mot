using System.Text.Json;
using System.Text.Json.Serialization;
using Pandorax.Mot.Models;

namespace Pandorax.Mot.Serialization.Converters;

/// <summary>
/// Converts source-specific MOT test API responses into <see cref="MotTestResponse"/> values.
/// </summary>
public sealed class MotTestResponseConverter : JsonConverter<MotTestResponse>
{
    /// <inheritdoc />
    public override MotTestResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument document = JsonDocument.ParseValue(ref reader);

        if (!document.RootElement.TryGetProperty("dataSource", out JsonElement dataSourceElement))
        {
            throw new JsonException("MOT test response did not include a dataSource value.");
        }

        string? dataSource = dataSourceElement.GetString();
        string rawJson = document.RootElement.GetRawText();

        return dataSource switch
        {
            "DVSA" => MotTestResponse.FromDvsa(Deserialize<DVSAMotTest>(rawJson, options)),
            "DVA NI" => MotTestResponse.FromDvani(Deserialize<DVANIMotTest>(rawJson, options)),
            "CVS" => MotTestResponse.FromCvs(Deserialize<CVSMotTest>(rawJson, options)),
            _ => throw new JsonException($"Unsupported MOT test dataSource value: {dataSource}."),
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, MotTestResponse value, JsonSerializerOptions options)
    {
        if (value.Dvsa is not null)
        {
            JsonSerializer.Serialize(writer, value.Dvsa, options);
            return;
        }

        if (value.Dvani is not null)
        {
            JsonSerializer.Serialize(writer, value.Dvani, options);
            return;
        }

        if (value.Cvs is not null)
        {
            JsonSerializer.Serialize(writer, value.Cvs, options);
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
