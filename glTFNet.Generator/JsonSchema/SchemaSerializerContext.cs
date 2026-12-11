using System.Text.Json.Serialization;
using glTFNet.Generator.JsonSchema.Converters;

namespace glTFNet.Generator.JsonSchema;

/// <summary>
///     The JSON context for the schema definitions.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    Converters =
    [
        typeof(SchemaTypeListConverter)
    ]
)]
[JsonSerializable(typeof(Schema))]
public partial class SchemaSerializerContext : JsonSerializerContext
{
}