using System.Text.Json;

namespace Pandorax.Mot.Serialization;

internal sealed class MotHistoryJsonSerializerOptions
{
    public static JsonSerializerOptions JsonSerializerOptions { get; } = BuildOptions();

    private static JsonSerializerOptions BuildOptions()
    {
        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);

        return options;
    }
}
