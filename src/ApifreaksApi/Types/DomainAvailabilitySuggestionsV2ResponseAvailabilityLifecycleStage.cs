using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage.DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStageSerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage
    : IStringEnum
{
    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage Registered =
        new(Values.Registered);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage Expired =
        new(Values.Expired);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage Redemption =
        new(Values.Redemption);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage PendingDelete =
        new(Values.PendingDelete);

    public static readonly DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage Restricted =
        new(Values.Restricted);

    public DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage(string value)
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
    public static DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage FromCustom(
        string value
    )
    {
        return new DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage(value);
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
        DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage value
    ) => value.Value;

    public static explicit operator DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage(
        string value
    ) => new(value);

    internal class DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStageSerializer
        : JsonConverter<DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage>
    {
        public override DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage Read(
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
            return new DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage ReadAsPropertyName(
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
            return new DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage value,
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
        public const string Registered = "registered";

        public const string Expired = "expired";

        public const string Redemption = "redemption";

        public const string PendingDelete = "pending_delete";

        public const string Restricted = "restricted";
    }
}
