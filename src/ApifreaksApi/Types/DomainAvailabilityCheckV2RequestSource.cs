using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilityCheckV2RequestSource.DomainAvailabilityCheckV2RequestSourceSerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilityCheckV2RequestSource : IStringEnum
{
    public static readonly DomainAvailabilityCheckV2RequestSource Dns = new(Values.Dns);

    public static readonly DomainAvailabilityCheckV2RequestSource Whois = new(Values.Whois);

    public DomainAvailabilityCheckV2RequestSource(string value)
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
    public static DomainAvailabilityCheckV2RequestSource FromCustom(string value)
    {
        return new DomainAvailabilityCheckV2RequestSource(value);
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

    public static bool operator ==(DomainAvailabilityCheckV2RequestSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DomainAvailabilityCheckV2RequestSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DomainAvailabilityCheckV2RequestSource value) =>
        value.Value;

    public static explicit operator DomainAvailabilityCheckV2RequestSource(string value) =>
        new(value);

    internal class DomainAvailabilityCheckV2RequestSourceSerializer
        : JsonConverter<DomainAvailabilityCheckV2RequestSource>
    {
        public override DomainAvailabilityCheckV2RequestSource Read(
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
            return new DomainAvailabilityCheckV2RequestSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2RequestSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilityCheckV2RequestSource ReadAsPropertyName(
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
            return new DomainAvailabilityCheckV2RequestSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2RequestSource value,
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
        public const string Dns = "dns";

        public const string Whois = "whois";
    }
}
