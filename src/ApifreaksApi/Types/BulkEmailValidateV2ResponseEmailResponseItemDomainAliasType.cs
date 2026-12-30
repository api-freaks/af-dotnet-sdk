using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType.BulkEmailValidateV2ResponseEmailResponseItemDomainAliasTypeSerializer)
)]
[Serializable]
public readonly record struct BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType
    : IStringEnum
{
    public static readonly BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType Free = new(
        Values.Free
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType Premium =
        new(Values.Premium);

    public BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType(string value)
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
    public static BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType FromCustom(
        string value
    )
    {
        return new BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType(value);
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
        BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType value
    ) => value.Value;

    public static explicit operator BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType(
        string value
    ) => new(value);

    internal class BulkEmailValidateV2ResponseEmailResponseItemDomainAliasTypeSerializer
        : JsonConverter<BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType>
    {
        public override BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType Read(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType ReadAsPropertyName(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType value,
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
        public const string Free = "free";

        public const string Premium = "premium";
    }
}
