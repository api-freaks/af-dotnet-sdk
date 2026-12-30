using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability.BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailabilitySerializer)
)]
[Serializable]
public readonly record struct BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability
    : IStringEnum
{
    public static readonly BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability Available =
        new(Values.Available);

    public static readonly BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability Unavailable =
        new(Values.Unavailable);

    public static readonly BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability Unknown =
        new(Values.Unknown);

    public BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability(
        string value
    )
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
    public static BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability FromCustom(
        string value
    )
    {
        return new BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability(
            value
        );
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
        BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability value
    ) => value.Value;

    public static explicit operator BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability(
        string value
    ) => new(value);

    internal class BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailabilitySerializer
        : JsonConverter<BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability>
    {
        public override BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability Read(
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
            return new BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability ReadAsPropertyName(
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
            return new BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability value,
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
        public const string Available = "AVAILABLE";

        public const string Unavailable = "UNAVAILABLE";

        public const string Unknown = "UNKNOWN";
    }
}
