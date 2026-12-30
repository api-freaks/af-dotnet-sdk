using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(typeof(EmailValidateV2ResponseRiskLevel.EmailValidateV2ResponseRiskLevelSerializer))]
[Serializable]
public readonly record struct EmailValidateV2ResponseRiskLevel : IStringEnum
{
    public static readonly EmailValidateV2ResponseRiskLevel Low = new(Values.Low);

    public static readonly EmailValidateV2ResponseRiskLevel Medium = new(Values.Medium);

    public static readonly EmailValidateV2ResponseRiskLevel High = new(Values.High);

    public EmailValidateV2ResponseRiskLevel(string value)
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
    public static EmailValidateV2ResponseRiskLevel FromCustom(string value)
    {
        return new EmailValidateV2ResponseRiskLevel(value);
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

    public static bool operator ==(EmailValidateV2ResponseRiskLevel value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EmailValidateV2ResponseRiskLevel value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EmailValidateV2ResponseRiskLevel value) => value.Value;

    public static explicit operator EmailValidateV2ResponseRiskLevel(string value) => new(value);

    internal class EmailValidateV2ResponseRiskLevelSerializer
        : JsonConverter<EmailValidateV2ResponseRiskLevel>
    {
        public override EmailValidateV2ResponseRiskLevel Read(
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
            return new EmailValidateV2ResponseRiskLevel(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseRiskLevel value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EmailValidateV2ResponseRiskLevel ReadAsPropertyName(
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
            return new EmailValidateV2ResponseRiskLevel(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseRiskLevel value,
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
