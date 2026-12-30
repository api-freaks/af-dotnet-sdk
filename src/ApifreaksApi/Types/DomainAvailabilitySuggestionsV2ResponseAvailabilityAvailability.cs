using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability.DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailabilitySerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability
    : IStringEnum
{
    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability Available =
        new(Values.Available);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability Unavailable =
        new(Values.Unavailable);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability Unknown =
        new(Values.Unknown);

    public DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability(string value)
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
    public static DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability FromCustom(
        string value
    )
    {
        return new DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability(value);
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
        DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability value
    ) => value.Value;

    public static explicit operator DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability(
        string value
    ) => new(value);

    internal class DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailabilitySerializer
        : JsonConverter<DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability>
    {
        public override DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability Read(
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
            return new DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability ReadAsPropertyName(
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
            return new DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability value,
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
