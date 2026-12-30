using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Wrapper with one result per entry.
/// </summary>
[Serializable]
public record BulkEmailValidateV2Response : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Array of results, one per entry, in the same order as the request. Each has the same fields as the Email Checker API response.
    /// </summary>
    [JsonPropertyName("emailResponse")]
    public IEnumerable<BulkEmailValidateV2ResponseEmailResponseItem> EmailResponse { get; set; } =
        new List<BulkEmailValidateV2ResponseEmailResponseItem>();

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
