using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using glTFNet.Generator.JsonSchema.Converters;

namespace glTFNet.Generator.JsonSchema;

/// <summary>
///     Defines a JSON schema. This does not implement the full specification. This is just enough to cover the usage in
///     the glTF specification. See https://json-schema.org/draft/2020-12/json-schema-core
/// </summary>
[Serializable]
public class Schema
{
    /// <summary>
    ///     Gets the schema id.
    /// </summary>
    [JsonPropertyName("$id")]
    public string? Id { get; set; }

    /// <summary>
    ///     Gets a reference to another schema.
    /// </summary>
    [JsonPropertyName("$ref")]
    public string? Ref { get; set; }

    /// <summary>
    ///     Gets the title of the schema.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    ///     Gets the description of the schema.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    ///     Gets the type list of the schema.
    /// </summary>
    public SchemaTypeList? Type { get; set; }

    /// <summary>
    ///     Gets the inner schema of the array elements.
    /// </summary>
    public Schema? Items { get; set; }

    /// <summary>
    ///     Gets a list of schemas, one of which this schema must match.
    /// </summary>
    public Schema[]? OneOf { get; set; }

    /// <summary>
    ///     Gets a list of schemas, all of which this schema must match.
    /// </summary>
    public Schema[]? AllOf { get; set; }

    /// <summary>
    ///     Gets a list of schemas, any of which this schema must match.
    /// </summary>
    public Schema[]? AnyOf { get; set; }

    /// <summary>
    ///     Gets a schema, which this schema must not match.
    /// </summary>
    public Schema? Not { get; set; }

    /// <summary>
    ///     Gets a constant value.
    /// </summary>
    public JsonNode? Const { get; set; }

    /// <summary>
    ///     Gets the default JSON value for this property or value.
    /// </summary>
    public JsonNode? Default { get; set; }

    /// <summary>
    ///     Gets the maximum number of allowed elements in this array.
    /// </summary>
    public long? MaxItems { get; set; }

    /// <summary>
    ///     Gets the minimum number of allowed elements in this array.
    /// </summary>
    public long? MinItems { get; set; }

    /// <summary>
    ///     Gets the maximum number of property in this object.
    /// </summary>
    public long? MaxProperties { get; set; }

    /// <summary>
    ///     Gets the maximum number of property in this object.
    /// </summary>
    public long? MinProperties { get; set; }

    /// <summary>
    ///     Gets the minimum allowed value.
    /// </summary>
    public JsonNode? Minimum { get; set; }

    /// <summary>
    ///     Gets the maximum allowed value.
    /// </summary>
    public JsonNode? Maximum { get; set; }

    /// <summary>
    ///     Gets the property schemas for this object.
    /// </summary>
    public Dictionary<string, Schema>? Properties { get; set; }

    /// <summary>
    ///     Gets if this schema is required to be set.
    /// </summary>
    public string[]? Required { get; set; }

    /// <summary>
    ///     Gets the schema for additional properties, not defined by <see cref="Properties" />.
    /// </summary>
    [JsonConverter(typeof(AdditionalPropertiesConverter))]
    public Schema? AdditionalProperties { get; set; }

    /// <summary>
    /// </summary>
    public Dictionary<string, Schema>? Definitions { get; set; }

    // Custom properties

    /// <summary>
    ///     Gets a detailed description (glTF custom property).
    /// </summary>
    [JsonPropertyName("gltf_detailedDescription")]
    public string? DetailedDescription { get; set; }

    /// <summary>
    ///     Gets a hint of the WebGl equivalent of this property (glTF custom property).
    /// </summary>
    [JsonPropertyName("gltf_webgl")]
    public string? WebGl { get; set; }
}