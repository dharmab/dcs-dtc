using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace DTC.Utilities;

/// <summary>
/// System.Text.Json options for presets, settings, data files, and messages from DCS.
/// https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview
/// </summary>
internal static class Json
{
    /// <summary>
    /// Reads and writes JSON the way Newtonsoft.Json did, so that files written by earlier
    /// versions of DTC still load.
    /// https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/migrate-from-newtonsoft
    /// </summary>
    public static readonly JsonSerializerOptions Options = new()
    {
        // Several models, such as the aircraft configurations and settings, use public fields.
        IncludeFields = true,
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        // Fills in objects and collections that constructors create, instead of replacing
        // them. Some systems expose them as read-only properties, and some constructors fill
        // dictionaries that a preset file contains only part of.
        // https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/populate-properties
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        // Writes characters such as ° and ’ in coordinates as-is instead of as \u escapes.
        // The JSON is never embedded in HTML, which the default escaping protects against.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { SkipDefaultValues } },
        Converters = { new BooleanOrStringConverter() },
    };

    /// <summary>
    /// Writes preset files. Omits null values to keep files short.
    /// </summary>
    /// <remarks>
    /// Values equal to the type default, such as 0 and false, must be written. Many models set
    /// a different default in their constructor, which loading would restore over an omitted
    /// value.
    /// </remarks>
    public static readonly JsonSerializerOptions PresetFileOptions = new(Options)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Serializes a value as its runtime type. Otherwise, a value declared as a base type
    /// such as <c>Configuration</c> is written without its subclass's properties.
    /// </summary>
    public static string Serialize(object value, JsonSerializerOptions? options = null)
    {
        return JsonSerializer.Serialize(value, value.GetType(), options ?? Options);
    }

    /// <summary>
    /// Parses a JSON object to read its properties without binding it to a type.
    /// Property names are case-sensitive.
    /// </summary>
    public static JsonObject ParseObject(string json)
    {
        var options = new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };
        return JsonNode.Parse(json, documentOptions: options)!.AsObject();
    }

    public static T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, Options);
    }

    public static object? Deserialize(string json, Type type)
    {
        return JsonSerializer.Deserialize(json, type, Options);
    }

    /// <summary>
    /// Reads a boolean from a JSON boolean or from a string such as <c>"true"</c>. The DCS
    /// scripts send booleans as strings, for example <c>DTCHook:sendToDTC</c> in hook.lua.
    /// </summary>
    private sealed class BooleanOrStringConverter : JsonConverter<bool>
    {
        public override bool Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            return reader.TokenType switch
            {
                JsonTokenType.True => true,
                JsonTokenType.False => false,
                JsonTokenType.String => bool.Parse(reader.GetString()!),
                _ => throw new JsonException($"Cannot read {reader.TokenType} as a boolean."),
            };
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteBooleanValue(value);
        }
    }

    /// <summary>
    /// Omits a property whose value equals its <see cref="DefaultValueAttribute"/>.
    /// </summary>
    private static void SkipDefaultValues(JsonTypeInfo typeInfo)
    {
        foreach (var property in typeInfo.Properties)
        {
            var attribute = property
                .AttributeProvider?.GetCustomAttributes(typeof(DefaultValueAttribute), true)
                .OfType<DefaultValueAttribute>()
                .FirstOrDefault();
            if (attribute is null)
            {
                continue;
            }
            property.ShouldSerialize = (_, value) => !Equals(value, attribute.Value);
        }
    }
}
