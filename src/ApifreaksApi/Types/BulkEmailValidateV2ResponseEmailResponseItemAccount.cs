using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Mailbox-level signals. Left out for a malformed address.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemAccount : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether the address is role-based, for example `admin@`, `support@`, `sales@`, `info@` or `contact@`.
    /// </summary>
    [JsonPropertyName("role")]
    public required bool Role { get; set; }

    /// <summary>
    /// Whether the mailbox is full. Returned only when the mail server response makes it clear.
    /// </summary>
    [JsonPropertyName("fullMailBox")]
    public bool? FullMailBox { get; set; }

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
