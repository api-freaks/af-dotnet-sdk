using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Returned when `sug` is anything but `true`: availability for the queried domain only, no suggestions.
/// </summary>
[Serializable]
public record DomainAvailabilitySuggestionsV2ResponseAvailability : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The domain that was checked. Internationalised names are returned in Punycode.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain { get; set; }

    /// <summary>
    /// AVAILABLE: the domain can be registered. UNAVAILABLE: it cannot. UNKNOWN: availability could not be determined.
    /// </summary>
    [JsonPropertyName("availability")]
    public required DomainAvailabilitySuggestionsV2ResponseAvailabilityAvailability Availability { get; set; }

    /// <summary>
    /// Where an UNAVAILABLE domain is in its lifecycle. Absent when availability is AVAILABLE or UNKNOWN. `expired`, `redemption` and `pending_delete` are reported only with `source=whois`.
    /// </summary>
    [JsonPropertyName("lifecycle_stage")]
    public DomainAvailabilitySuggestionsV2ResponseAvailabilityLifecycleStage? LifecycleStage { get; set; }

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
    /// Restricted is returned when the registry WHOIS reports the name as reserved or blocked.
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
