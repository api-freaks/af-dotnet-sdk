using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(DomainAvailabilityCheckV2ResponseLifecycleStage.DomainAvailabilityCheckV2ResponseLifecycleStageSerializer)
)]
[Serializable]
public readonly record struct DomainAvailabilityCheckV2ResponseLifecycleStage : IStringEnum
{
    public static readonly DomainAvailabilityCheckV2ResponseLifecycleStage Registered = new(
        Values.Registered
    );

    public static readonly DomainAvailabilityCheckV2ResponseLifecycleStage Expired = new(
        Values.Expired
    );

    public static readonly DomainAvailabilityCheckV2ResponseLifecycleStage Redemption = new(
        Values.Redemption
    );

    public static readonly DomainAvailabilityCheckV2ResponseLifecycleStage PendingDelete = new(
        Values.PendingDelete
    );

    public static readonly DomainAvailabilityCheckV2ResponseLifecycleStage Restricted = new(
        Values.Restricted
    );

    public DomainAvailabilityCheckV2ResponseLifecycleStage(string value)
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
    public static DomainAvailabilityCheckV2ResponseLifecycleStage FromCustom(string value)
    {
        return new DomainAvailabilityCheckV2ResponseLifecycleStage(value);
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
        DomainAvailabilityCheckV2ResponseLifecycleStage value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        DomainAvailabilityCheckV2ResponseLifecycleStage value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(DomainAvailabilityCheckV2ResponseLifecycleStage value) =>
        value.Value;

    public static explicit operator DomainAvailabilityCheckV2ResponseLifecycleStage(string value) =>
        new(value);

    internal class DomainAvailabilityCheckV2ResponseLifecycleStageSerializer
        : JsonConverter<DomainAvailabilityCheckV2ResponseLifecycleStage>
    {
        public override DomainAvailabilityCheckV2ResponseLifecycleStage Read(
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
            return new DomainAvailabilityCheckV2ResponseLifecycleStage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2ResponseLifecycleStage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DomainAvailabilityCheckV2ResponseLifecycleStage ReadAsPropertyName(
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
            return new DomainAvailabilityCheckV2ResponseLifecycleStage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DomainAvailabilityCheckV2ResponseLifecycleStage value,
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
