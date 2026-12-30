using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Returned when `sug` is omitted or `true`: the suggested domains.
/// </summary>
[Serializable]
public record DomainAvailabilitySuggestionsV2ResponseDomainAvailableResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("domain_available_response")]
    public IEnumerable<DomainAvailabilitySuggestionsV2ResponseDomainAvailableResponseDomainAvailableResponseItem> DomainAvailableResponse { get; set; } =
        new List<DomainAvailabilitySuggestionsV2ResponseDomainAvailableResponseDomainAvailableResponseItem>();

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
