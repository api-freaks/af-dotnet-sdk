using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Threat and anonymity profile of the IP address.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemAddressSecurity : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Risk score of the IP address. Higher values mean higher security risk.
    /// </summary>
    [JsonPropertyName("threat_score")]
    public int? ThreatScore { get; set; }

    /// <summary>
    /// Whether the IP address is routed through the Tor network.
    /// </summary>
    [JsonPropertyName("is_tor")]
    public bool? IsTor { get; set; }

    /// <summary>
    /// Whether the IP address operates as a proxy server.
    /// </summary>
    [JsonPropertyName("is_proxy")]
    public bool? IsProxy { get; set; }

    /// <summary>
    /// Type of proxy, for example `VPN`, `HTTP` or `SOCKS`. Included only when `is_proxy` is `true`, and not for every proxy.
    /// </summary>
    [JsonPropertyName("proxy_type")]
    public string? ProxyType { get; set; }

    /// <summary>
    /// Service operating the proxy. Included only when `is_proxy` is `true`.
    /// </summary>
    [JsonPropertyName("proxy_provider")]
    public string? ProxyProvider { get; set; }

    /// <summary>
    /// Whether the IP address hides the identity of its user.
    /// </summary>
    [JsonPropertyName("is_anonymous")]
    public bool? IsAnonymous { get; set; }

    /// <summary>
    /// Whether the IP address is a confirmed malicious source.
    /// </summary>
    [JsonPropertyName("is_known_attacker")]
    public bool? IsKnownAttacker { get; set; }

    /// <summary>
    /// Whether the IP address is associated with sending spam.
    /// </summary>
    [JsonPropertyName("is_spam")]
    public bool? IsSpam { get; set; }

    /// <summary>
    /// Whether the IP address belongs to a bot network.
    /// </summary>
    [JsonPropertyName("is_bot")]
    public bool? IsBot { get; set; }

    /// <summary>
    /// Whether the IP address belongs to a cloud provider.
    /// </summary>
    [JsonPropertyName("is_cloud_provider")]
    public bool? IsCloudProvider { get; set; }

    /// <summary>
    /// Name of the cloud or hosting provider. An empty string when there is none.
    /// </summary>
    [JsonPropertyName("cloud_provider")]
    public string? CloudProvider { get; set; }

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
