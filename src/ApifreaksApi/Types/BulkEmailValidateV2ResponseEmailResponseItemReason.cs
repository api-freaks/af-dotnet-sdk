using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[JsonConverter(
    typeof(BulkEmailValidateV2ResponseEmailResponseItemReason.BulkEmailValidateV2ResponseEmailResponseItemReasonSerializer)
)]
[Serializable]
public readonly record struct BulkEmailValidateV2ResponseEmailResponseItemReason : IStringEnum
{
    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason AcceptedEmail = new(
        Values.AcceptedEmail
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason RejectedEmail = new(
        Values.RejectedEmail
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason InvalidEmail = new(
        Values.InvalidEmail
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason InvalidDomain = new(
        Values.InvalidDomain
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason MailboxFull = new(
        Values.MailboxFull
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason Greylisted = new(
        Values.Greylisted
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason UnavailableSmtp = new(
        Values.UnavailableSmtp
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason Timeout = new(
        Values.Timeout
    );

    public static readonly BulkEmailValidateV2ResponseEmailResponseItemReason Unknown = new(
        Values.Unknown
    );

    public BulkEmailValidateV2ResponseEmailResponseItemReason(string value)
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
    public static BulkEmailValidateV2ResponseEmailResponseItemReason FromCustom(string value)
    {
        return new BulkEmailValidateV2ResponseEmailResponseItemReason(value);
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
        BulkEmailValidateV2ResponseEmailResponseItemReason value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BulkEmailValidateV2ResponseEmailResponseItemReason value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        BulkEmailValidateV2ResponseEmailResponseItemReason value
    ) => value.Value;

    public static explicit operator BulkEmailValidateV2ResponseEmailResponseItemReason(
        string value
    ) => new(value);

    internal class BulkEmailValidateV2ResponseEmailResponseItemReasonSerializer
        : JsonConverter<BulkEmailValidateV2ResponseEmailResponseItemReason>
    {
        public override BulkEmailValidateV2ResponseEmailResponseItemReason Read(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkEmailValidateV2ResponseEmailResponseItemReason ReadAsPropertyName(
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
            return new BulkEmailValidateV2ResponseEmailResponseItemReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkEmailValidateV2ResponseEmailResponseItemReason value,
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
