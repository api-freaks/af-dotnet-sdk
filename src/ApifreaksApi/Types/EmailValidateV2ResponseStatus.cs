using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(typeof(EmailValidateV2ResponseStatus.EmailValidateV2ResponseStatusSerializer))]
[Serializable]
public readonly record struct EmailValidateV2ResponseStatus : IStringEnum
{
    public static readonly EmailValidateV2ResponseStatus Valid = new(Values.Valid);

    public static readonly EmailValidateV2ResponseStatus AcceptAll = new(Values.AcceptAll);

    public static readonly EmailValidateV2ResponseStatus Invalid = new(Values.Invalid);

    public static readonly EmailValidateV2ResponseStatus Risky = new(Values.Risky);

    public static readonly EmailValidateV2ResponseStatus Unknown = new(Values.Unknown);

    public EmailValidateV2ResponseStatus(string value)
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
    public static EmailValidateV2ResponseStatus FromCustom(string value)
    {
        return new EmailValidateV2ResponseStatus(value);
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

    public static bool operator ==(EmailValidateV2ResponseStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EmailValidateV2ResponseStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EmailValidateV2ResponseStatus value) => value.Value;

    public static explicit operator EmailValidateV2ResponseStatus(string value) => new(value);

    internal class EmailValidateV2ResponseStatusSerializer
        : JsonConverter<EmailValidateV2ResponseStatus>
    {
        public override EmailValidateV2ResponseStatus Read(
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
            return new EmailValidateV2ResponseStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EmailValidateV2ResponseStatus ReadAsPropertyName(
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
            return new EmailValidateV2ResponseStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseStatus value,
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
