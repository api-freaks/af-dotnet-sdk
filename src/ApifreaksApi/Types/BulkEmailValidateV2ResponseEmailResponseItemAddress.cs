using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Geolocation and security data for the IP address. Returned only when an `ip` was sent. An invalid or reserved IP returns only `validIpAddress`, set to `false`.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemAddress : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether the IP address was recognized by the geolocation provider. `false` for an invalid or reserved IP, which is still a 200 response.
    /// </summary>
    [JsonPropertyName("validIpAddress")]
    public bool? ValidIpAddress { get; set; }

    /// <summary>
    /// Geolocation data for the IP address.
    /// </summary>
    [JsonPropertyName("location")]
    public BulkEmailValidateV2ResponseEmailResponseItemAddressLocation? Location { get; set; }

    /// <summary>
    /// Threat and anonymity profile of the IP address.
    /// </summary>
    [JsonPropertyName("security")]
    public BulkEmailValidateV2ResponseEmailResponseItemAddressSecurity? Security { get; set; }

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
