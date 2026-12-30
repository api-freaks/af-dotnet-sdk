using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilityCheckV2RequestFormat.DomainAvailabilityCheckV2RequestFormatSerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilityCheckV2RequestFormat : IStringEnum
{
    public static readonly DomainAvailabilityCheckV2RequestFormat Json = new(Values.Json);

    public static readonly DomainAvailabilityCheckV2RequestFormat Xml = new(Values.Xml);

    public DomainAvailabilityCheckV2RequestFormat(string value)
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
    public static DomainAvailabilityCheckV2RequestFormat FromCustom(string value)
    {
        return new DomainAvailabilityCheckV2RequestFormat(value);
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

    public static bool operator ==(DomainAvailabilityCheckV2RequestFormat value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DomainAvailabilityCheckV2RequestFormat value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DomainAvailabilityCheckV2RequestFormat value) =>
        value.Value;

    public static explicit operator DomainAvailabilityCheckV2RequestFormat(string value) =>
        new(value);

    internal class DomainAvailabilityCheckV2RequestFormatSerializer
        : JsonConverter<DomainAvailabilityCheckV2RequestFormat>
    {
        public override DomainAvailabilityCheckV2RequestFormat Read(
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
            return new DomainAvailabilityCheckV2RequestFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2RequestFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilityCheckV2RequestFormat ReadAsPropertyName(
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
            return new DomainAvailabilityCheckV2RequestFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2RequestFormat value,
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
