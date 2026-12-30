using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkDomainAvailabilityCheckV2RequestSource.BulkDomainAvailabilityCheckV2RequestSourceSerializer)
)]
[Serializable]
public readonly record struct BulkDomainAvailabilityCheckV2RequestSource : IStringEnum
{
    public static readonly BulkDomainAvailabilityCheckV2RequestSource Dns = new(Values.Dns);

    public static readonly BulkDomainAvailabilityCheckV2RequestSource Whois = new(Values.Whois);

    public BulkDomainAvailabilityCheckV2RequestSource(string value)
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
    public static BulkDomainAvailabilityCheckV2RequestSource FromCustom(string value)
    {
        return new BulkDomainAvailabilityCheckV2RequestSource(value);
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
        BulkDomainAvailabilityCheckV2RequestSource value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkDomainAvailabilityCheckV2RequestSource value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(BulkDomainAvailabilityCheckV2RequestSource value) =>
        value.Value;

    public static explicit operator BulkDomainAvailabilityCheckV2RequestSource(string value) =>
        new(value);

    internal class BulkDomainAvailabilityCheckV2RequestSourceSerializer
        : JsonConverter<BulkDomainAvailabilityCheckV2RequestSource>
    {
        public override BulkDomainAvailabilityCheckV2RequestSource Read(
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
            return new BulkDomainAvailabilityCheckV2RequestSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkDomainAvailabilityCheckV2RequestSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkDomainAvailabilityCheckV2RequestSource ReadAsPropertyName(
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
            return new BulkDomainAvailabilityCheckV2RequestSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkDomainAvailabilityCheckV2RequestSource value,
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
