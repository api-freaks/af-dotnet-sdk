using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// DNS records of the email domain. Left out when the domain publishes neither an MX nor an A record, and for a malformed address.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemDns : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Every mail host at the domain's lowest MX preference, not just one. Hostnames keep their trailing dot. `["."]` means the domain publishes a null MX and accepts no mail at all. Left out when the domain has no MX record: check `aRecord` in that case.
    /// </summary>
    [JsonPropertyName("mxRecord")]
    public IEnumerable<string>? MxRecord { get; set; }

    /// <summary>
    /// IPv4 addresses from the A records of the domain. Returned when the domain has no MX record but does resolve.
    /// </summary>
    [JsonPropertyName("aRecord")]
    public IEnumerable<string>? ARecord { get; set; }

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
