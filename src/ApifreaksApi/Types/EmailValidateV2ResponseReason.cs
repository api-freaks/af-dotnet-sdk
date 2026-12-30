using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(typeof(EmailValidateV2ResponseReason.EmailValidateV2ResponseReasonSerializer))]
[Serializable]
public readonly record struct EmailValidateV2ResponseReason : IStringEnum
{
    public static readonly EmailValidateV2ResponseReason AcceptedEmail = new(Values.AcceptedEmail);

    public static readonly EmailValidateV2ResponseReason RejectedEmail = new(Values.RejectedEmail);

    public static readonly EmailValidateV2ResponseReason InvalidEmail = new(Values.InvalidEmail);

    public static readonly EmailValidateV2ResponseReason InvalidDomain = new(Values.InvalidDomain);

    public static readonly EmailValidateV2ResponseReason MailboxFull = new(Values.MailboxFull);

    public static readonly EmailValidateV2ResponseReason Greylisted = new(Values.Greylisted);

    public static readonly EmailValidateV2ResponseReason UnavailableSmtp = new(
        Values.UnavailableSmtp
    );

    public static readonly EmailValidateV2ResponseReason Timeout = new(Values.Timeout);

    public static readonly EmailValidateV2ResponseReason Unknown = new(Values.Unknown);

    public EmailValidateV2ResponseReason(string value)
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
    public static EmailValidateV2ResponseReason FromCustom(string value)
    {
        return new EmailValidateV2ResponseReason(value);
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

    public static bool operator ==(EmailValidateV2ResponseReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EmailValidateV2ResponseReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EmailValidateV2ResponseReason value) => value.Value;

    public static explicit operator EmailValidateV2ResponseReason(string value) => new(value);

    internal class EmailValidateV2ResponseReasonSerializer
        : JsonConverter<EmailValidateV2ResponseReason>
    {
        public override EmailValidateV2ResponseReason Read(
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
            return new EmailValidateV2ResponseReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EmailValidateV2ResponseReason ReadAsPropertyName(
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
            return new EmailValidateV2ResponseReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EmailValidateV2ResponseReason value,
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
        public const string AcceptedEmail = "accepted_email";

        public const string RejectedEmail = "rejected_email";

        public const string InvalidEmail = "invalid_email";

        public const string InvalidDomain = "invalid_domain";

        public const string MailboxFull = "mailbox_full";

        public const string Greylisted = "greylisted";

        public const string UnavailableSmtp = "unavailable_smtp";

        public const string Timeout = "timeout";

        public const string Unknown = "unknown";
    }
}
