using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(EmailValidateV2ResponseDomainAliasType.EmailValidateV2ResponseDomainAliasTypeSerializer)
)]
[Serializable]
public readonly record struct EmailValidateV2ResponseDomainAliasType : IStringEnum
{
    public static readonly EmailValidateV2ResponseDomainAliasType Free = new(Values.Free);

    public static readonly EmailValidateV2ResponseDomainAliasType Premium = new(Values.Premium);

    public EmailValidateV2ResponseDomainAliasType(string value)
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
    public static EmailValidateV2ResponseDomainAliasType FromCustom(string value)
    {
        return new EmailValidateV2ResponseDomainAliasType(value);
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

    public static bool operator ==(EmailValidateV2ResponseDomainAliasType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EmailValidateV2ResponseDomainAliasType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EmailValidateV2ResponseDomainAliasType value) =>
        value.Value;

    public static explicit operator EmailValidateV2ResponseDomainAliasType(string value) =>
        new(value);

    internal class EmailValidateV2ResponseDomainAliasTypeSerializer
        : JsonConverter<EmailValidateV2ResponseDomainAliasType>
    {
        public override EmailValidateV2ResponseDomainAliasType Read(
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
            return new EmailValidateV2ResponseDomainAliasType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseDomainAliasType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EmailValidateV2ResponseDomainAliasType ReadAsPropertyName(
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
            return new EmailValidateV2ResponseDomainAliasType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseDomainAliasType value,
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
