using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilitySuggestionsV2RequestFormat.DomainAvailabilitySuggestionsV2RequestFormatSerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilitySuggestionsV2RequestFormat : IStringEnum
{
    public static readonly DomainAvailabilitySuggestionsV2RequestFormat Json = new(Values.Json);

    public static readonly DomainAvailabilitySuggestionsV2RequestFormat Xml = new(Values.Xml);

    public DomainAvailabilitySuggestionsV2RequestFormat(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static DomainAvailabilitySuggestionsV2RequestFormat FromCustom(string value)
    {
        return new DomainAvailabilitySuggestionsV2RequestFormat(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(
        DomainAvailabilitySuggestionsV2RequestFormat value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        DomainAvailabilitySuggestionsV2RequestFormat value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(DomainAvailabilitySuggestionsV2RequestFormat value) =>
        value.Value;

    public static explicit operator DomainAvailabilitySuggestionsV2RequestFormat(string value) =>
        new(value);

    internal class DomainAvailabilitySuggestionsV2RequestFormatSerializer
        : JsonConverter<DomainAvailabilitySuggestionsV2RequestFormat>
    {
        public override DomainAvailabilitySuggestionsV2RequestFormat Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new DomainAvailabilitySuggestionsV2RequestFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2RequestFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilitySuggestionsV2RequestFormat ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new DomainAvailabilitySuggestionsV2RequestFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2RequestFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Json = "json";

        public const string Xml = "xml";
    }
}
