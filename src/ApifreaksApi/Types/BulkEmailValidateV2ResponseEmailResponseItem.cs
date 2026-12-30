using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Validation result for one email address.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether the validation finished. `false` when it could not be completed, for example on a timeout. The response is then still a 200, without `riskScore` and `riskLevel`.
    /// </summary>
    [JsonPropertyName("success")]
    public required bool Success { get; set; }

    /// <summary>
    /// The email address submitted for validation, as sent.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    /// <summary>
    /// The label sent in the request. Returned only when a `name` was sent.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Deliverability assessment, always one of five values. `valid`: the mail server accepted the mailbox. `accept_all`: the server accepted the address, but the domain accepts every address, so the mailbox itself is unconfirmed. `invalid`: the address cannot receive mail. `risky`: the mailbox exists but delivery is likely to fail. `unknown`: no definite answer could be obtained, for example when the server asked to try again later or would not talk to the verifier.
    /// </summary>
    [JsonPropertyName("status")]
    public required BulkEmailValidateV2ResponseEmailResponseItemStatus Status { get; set; }

    /// <summary>
    /// Whether the address is well-formed (RFC 5322). When `false`, `status` is always `invalid` and `reason` is `invalid_email` or `invalid_domain`.
    /// </summary>
    [JsonPropertyName("validSyntax")]
    public required bool ValidSyntax { get; set; }

    /// <summary>
    /// A fixed code for the outcome, always present. Branch on it rather than showing it to people. `accepted_email`: the mailbox was accepted, with status `valid`, or `accept_all` when the domain is catch-all. `rejected_email`: the mail server rejected the mailbox, status `invalid`. `invalid_email`: the address is malformed, for example a doubled @ sign, a space or a trailing dot, status `invalid`. `invalid_domain`: the domain is not a real domain name, has no MX record or accepts no mail, status `invalid`. `mailbox_full`: the mailbox is full, status `risky`. `greylisted`: the server asked the verifier to try again later, status `unknown`, and a later check often succeeds. `unavailable_smtp`: the mail server would not talk to the verifier, status `unknown`. `timeout`: the check could not finish in time. With status `unknown`, try the address again. With status `accept_all`, the domain accepts mail but the mailbox could not be confirmed in time, for example at a catch-all free provider such as Yahoo, and checking again shortly after usually gives `valid` or `invalid`. `unknown`: the outcome could not be determined, status `unknown`.
    /// </summary>
    [JsonPropertyName("reason")]
    public required BulkEmailValidateV2ResponseEmailResponseItemReason Reason { get; set; }

    /// <summary>
    /// A sentence for the outcome, meant for display. Left out when `status` is `valid`. The wording may change, so base logic on `status` and `reason`, not on this text.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// How risky it is to accept this address, from 0 (lowest risk) to 100 (highest). It combines the verification result, the domain's reputation (disposable, spam, alias service, free provider), whether it is a role account and, if `ip` is sent, the reputation of that IP address. Left out when `success` is `false`: treat a missing score as unknown, not as low risk.
    /// </summary>
    [JsonPropertyName("riskScore")]
    public int? RiskScore { get; set; }

    /// <summary>
    /// Band for `riskScore`, sent exactly when `riskScore` is. Branch on this rather than on fixed score numbers, since the cut-offs may be tuned. `low`: 0 to 29. `medium`: 30 to 69. `high`: 70 to 100.
    /// </summary>
    [JsonPropertyName("riskLevel")]
    public BulkEmailValidateV2ResponseEmailResponseItemRiskLevel? RiskLevel { get; set; }

    /// <summary>
    /// Domain of the email address, with its reputation flags.
    /// </summary>
    [JsonPropertyName("domain")]
    public BulkEmailValidateV2ResponseEmailResponseItemDomain? Domain { get; set; }

    /// <summary>
    /// Mailbox-level signals. Left out for a malformed address.
    /// </summary>
    [JsonPropertyName("account")]
    public BulkEmailValidateV2ResponseEmailResponseItemAccount? Account { get; set; }

    /// <summary>
    /// DNS records of the email domain. Left out when the domain publishes neither an MX nor an A record, and for a malformed address.
    /// </summary>
    [JsonPropertyName("dns")]
    public BulkEmailValidateV2ResponseEmailResponseItemDns? Dns { get; set; }

    /// <summary>
    /// The IP address sent in the request. Returned only when an `ip` was sent.
    /// </summary>
    [JsonPropertyName("ip")]
    public string? Ip { get; set; }

    /// <summary>
    /// Geolocation and security data for the IP address. Returned only when an `ip` was sent. An invalid or reserved IP returns only `validIpAddress`, set to `false`.
    /// </summary>
    [JsonPropertyName("address")]
    public BulkEmailValidateV2ResponseEmailResponseItemAddress? Address { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
