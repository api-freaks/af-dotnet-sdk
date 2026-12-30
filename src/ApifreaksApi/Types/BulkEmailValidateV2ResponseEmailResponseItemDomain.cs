using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Domain of the email address, with its reputation flags.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemDomain : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Domain part of the email address.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Whether the domain resolves and is set up for mail.
    /// </summary>
    [JsonPropertyName("validDomain")]
    public required bool ValidDomain { get; set; }

    /// <summary>
    /// Whether the domain belongs to a known temporary or disposable email provider. Left out when no domain can be read from the address.
    /// </summary>
    [JsonPropertyName("disposable")]
    public bool? Disposable { get; set; }

    /// <summary>
    /// Whether the domain is listed in spam databases. Left out when no domain can be read from the address.
    /// </summary>
    [JsonPropertyName("spam")]
    public bool? Spam { get; set; }

    /// <summary>
    /// Whether the domain is a free or consumer email provider. Left out when no domain can be read from the address.
    /// </summary>
    [JsonPropertyName("free")]
    public bool? Free { get; set; }

    /// <summary>
    /// Whether the domain is an alias service, for example duck.com, SimpleLogin or addy.io, that forwards mail to a real, lasting inbox under a different address. An alias domain is not reported as `disposable`.
    /// </summary>
    [JsonPropertyName("alias")]
    public required bool Alias { get; set; }

    /// <summary>
    /// Returned only when `alias` is `true`. `free`: anyone can create aliases at this service for free. `premium`: the service needs a paid plan for aliases, or offers both free and paid plans.
    /// </summary>
    [JsonPropertyName("aliasType")]
    public BulkEmailValidateV2ResponseEmailResponseItemDomainAliasType? AliasType { get; set; }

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
