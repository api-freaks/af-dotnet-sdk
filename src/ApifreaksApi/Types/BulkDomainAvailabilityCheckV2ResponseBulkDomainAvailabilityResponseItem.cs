using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItem
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The registrable domain that was checked, in lowercase, which can differ from the text sent. Internationalised names are returned in Punycode.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain { get; set; }

    /// <summary>
    /// AVAILABLE: the domain can be registered. UNAVAILABLE: it cannot. UNKNOWN: availability could not be determined.
    /// </summary>
    [JsonPropertyName("availability")]
    public required BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemAvailability Availability { get; set; }

    /// <summary>
    /// Where an UNAVAILABLE domain is in its lifecycle. Absent when availability is AVAILABLE or UNKNOWN. `expired`, `redemption` and `pending_delete` are reported only with `source=whois`.
    /// </summary>
    [JsonPropertyName("lifecycle_stage")]
    public BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItemLifecycleStage? LifecycleStage { get; set; }

    /// <summary>
    /// Expiry date (YYYY-MM-DD) from the live WHOIS record, or the registry date when the registrar gives none. Left out when the record has none. Only with `source=whois`.
    /// </summary>
    [JsonPropertyName("expiry_date")]
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>
    /// Status codes from the registrar and the registry together, in lowercase, for example clienttransferprohibited, redemptionperiod or pendingdelete. Left out when the record has none. Only with `source=whois`.
    /// </summary>
    [JsonPropertyName("domain_status")]
    public IEnumerable<string>? DomainStatus { get; set; }

    /// <summary>
    /// Whether this domain was processed. false goes with availability UNKNOWN.
    /// </summary>
    [JsonPropertyName("status")]
    public required bool Status { get; set; }

    /// <summary>
    /// Why the domain could not be checked, or Restricted for a restricted domain. Left out otherwise.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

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
