using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilityCheckV2ResponseAvailability.DomainAvailabilityCheckV2ResponseAvailabilitySerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilityCheckV2ResponseAvailability : IStringEnum
{
    public static readonly DomainAvailabilityCheckV2ResponseAvailability Available = new(
        Values.Available
    );

    public static readonly DomainAvailabilityCheckV2ResponseAvailability Unavailable = new(
        Values.Unavailable
    );

    public static readonly DomainAvailabilityCheckV2ResponseAvailability Unknown = new(
        Values.Unknown
    );

    public DomainAvailabilityCheckV2ResponseAvailability(string value)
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
    public static DomainAvailabilityCheckV2ResponseAvailability FromCustom(string value)
    {
        return new DomainAvailabilityCheckV2ResponseAvailability(value);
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
        DomainAvailabilityCheckV2ResponseAvailability value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        DomainAvailabilityCheckV2ResponseAvailability value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(DomainAvailabilityCheckV2ResponseAvailability value) =>
        value.Value;

    public static explicit operator DomainAvailabilityCheckV2ResponseAvailability(string value) =>
        new(value);

    internal class DomainAvailabilityCheckV2ResponseAvailabilitySerializer
        : JsonConverter<DomainAvailabilityCheckV2ResponseAvailability>
    {
        public override DomainAvailabilityCheckV2ResponseAvailability Read(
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
            return new DomainAvailabilityCheckV2ResponseAvailability(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2ResponseAvailability value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilityCheckV2ResponseAvailability ReadAsPropertyName(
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
            return new DomainAvailabilityCheckV2ResponseAvailability(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2ResponseAvailability value,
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
