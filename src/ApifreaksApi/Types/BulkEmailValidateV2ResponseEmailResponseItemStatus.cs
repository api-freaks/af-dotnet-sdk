using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkEmailValidateV2ResponseEmailResponseItemStatus.BulkEmailValidateV2ResponseEmailResponseItemStatusSerializer)
)]
[Serializable]
public readonly record struct BulkEmailValidateV2ResponseEmailResponseItemStatus : IStringEnum
{
    public static readonly BulkEmailValidateV2ResponseEmailResponseItemStatus Valid = new(
        Values.Valid
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemStatus AcceptAll = new(
        Values.AcceptAll
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemStatus Invalid = new(
        Values.Invalid
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemStatus Risky = new(
        Values.Risky
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemStatus Unknown = new(
        Values.Unknown
    );

    public BulkEmailValidateV2ResponseEmailResponseItemStatus(string value)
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
    public static BulkEmailValidateV2ResponseEmailResponseItemStatus FromCustom(string value)
    {
        return new BulkEmailValidateV2ResponseEmailResponseItemStatus(value);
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
        BulkEmailValidateV2ResponseEmailResponseItemStatus value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkEmailValidateV2ResponseEmailResponseItemStatus value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        BulkEmailValidateV2ResponseEmailResponseItemStatus value
    ) => value.Value;

    public static explicit operator BulkEmailValidateV2ResponseEmailResponseItemStatus(
        string value
    ) => new(value);

    internal class BulkEmailValidateV2ResponseEmailResponseItemStatusSerializer
        : JsonConverter<BulkEmailValidateV2ResponseEmailResponseItemStatus>
    {
        public override BulkEmailValidateV2ResponseEmailResponseItemStatus Read(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkEmailValidateV2ResponseEmailResponseItemStatus ReadAsPropertyName(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemStatus value,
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
        public const string Valid = "valid";

        public const string AcceptAll = "accept_all";

        public const string Invalid = "invalid";

        public const string Risky = "risky";

        public const string Unknown = "unknown";
    }
}
