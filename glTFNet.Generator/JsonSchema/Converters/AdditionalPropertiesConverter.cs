using System.Text.Json;
using System.Text.Json.Serialization;

namespace glTFNet.Generator.JsonSchema.Converters;

/// <summary>
///     A special converter for the AdditionalProperties parameter to handle a schema or a boolean.
/// </summary>
public class AdditionalPropertiesConverter : JsonConverter<Schema>
{
    /// <inheritdoc />
    public override Schema? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.StartObject => JsonSerializer.Deserialize<Schema>(ref reader, options),
            JsonTokenType.False => null,
            JsonTokenType.True => new Schema(),
            _ => throw new JsonException($"Unexpected token type: {reader.TokenType}")
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Schema value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }
}