using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record BulkDomainAvailabilityCheckV2Response : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// One result per distinct entry, in no guaranteed order.
    /// </summary>
    [JsonPropertyName("bulk_domain_availability_response")]
    public IEnumerable<BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItem> BulkDomainAvailabilityResponse { get; set; } =
        new List<BulkDomainAvailabilityCheckV2ResponseBulkDomainAvailabilityResponseItem>();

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
