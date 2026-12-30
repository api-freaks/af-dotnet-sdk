using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkEmailValidateV2ResponseEmailResponseItemRiskLevel.BulkEmailValidateV2ResponseEmailResponseItemRiskLevelSerializer)
)]
[Serializable]
public readonly record struct BulkEmailValidateV2ResponseEmailResponseItemRiskLevel : IStringEnum
{
    public static readonly BulkEmailValidateV2ResponseEmailResponseItemRiskLevel Low = new(
        Values.Low
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemRiskLevel Medium = new(
        Values.Medium
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemRiskLevel High = new(
        Values.High
    );

    public BulkEmailValidateV2ResponseEmailResponseItemRiskLevel(string value)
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
    public static BulkEmailValidateV2ResponseEmailResponseItemRiskLevel FromCustom(string value)
    {
        return new BulkEmailValidateV2ResponseEmailResponseItemRiskLevel(value);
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
        BulkEmailValidateV2ResponseEmailResponseItemRiskLevel value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkEmailValidateV2ResponseEmailResponseItemRiskLevel value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        BulkEmailValidateV2ResponseEmailResponseItemRiskLevel value
    ) => value.Value;

    public static explicit operator BulkEmailValidateV2ResponseEmailResponseItemRiskLevel(
        string value
    ) => new(value);

    internal class BulkEmailValidateV2ResponseEmailResponseItemRiskLevelSerializer
        : JsonConverter<BulkEmailValidateV2ResponseEmailResponseItemRiskLevel>
    {
        public override BulkEmailValidateV2ResponseEmailResponseItemRiskLevel Read(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemRiskLevel(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemRiskLevel value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkEmailValidateV2ResponseEmailResponseItemRiskLevel ReadAsPropertyName(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemRiskLevel(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemRiskLevel value,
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
        public const string Low = "low";

        public const string Medium = "medium";

        public const string High = "high";
    }
}
