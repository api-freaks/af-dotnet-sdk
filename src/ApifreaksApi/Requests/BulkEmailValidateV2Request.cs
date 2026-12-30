using ApifreaksApi.Core;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record BulkEmailValidateV2Request
{
    /// <summary>
    /// Your API key
    /// </summary>
    [JsonIgnore]
    public required string ApiKey { get; set; }

    /// <summary>
    /// Response format: json or xml. Any other value returns a 406.
    /// </summary>
    [JsonIgnore]
    public BulkEmailValidateV2RequestFormat? Format { get; set; }

    /// <summary>
    /// Entries to check, from 1 to 100 per request. A null entry, or an entry with a missing or blank `email`, rejects the whole request with a 400.
    /// </summary>
    [JsonPropertyName("emailData")]
    public IEnumerable<BulkEmailValidateV2RequestEmailDataItem> EmailData { get; set; } =
        new List<BulkEmailValidateV2RequestEmailDataItem>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
