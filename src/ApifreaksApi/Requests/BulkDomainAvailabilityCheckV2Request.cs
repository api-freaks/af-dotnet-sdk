using ApifreaksApi.Core;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record BulkDomainAvailabilityCheckV2Request
{
    /// <summary>
    /// Your API key
    /// </summary>
    [JsonIgnore]
    public required string ApiKey { get; set; }

    /// <summary>
    /// Format of the response: json or xml.
    /// </summary>
    [JsonIgnore]
    public BulkDomainAvailabilityCheckV2RequestFormat? Format { get; set; }

    /// <summary>
    /// Data source: dns (default) or whois. whois can also return expiry_date and domain_status, and the two sources can disagree on availability itself: a name dns reports as AVAILABLE can be UNAVAILABLE in whois.
    /// </summary>
    [JsonIgnore]
    public BulkDomainAvailabilityCheckV2RequestSource? Source { get; set; }

    /// <summary>
    /// List of domain names to check. Maximum 100 domains per request.
    /// </summary>
    [JsonPropertyName("domainNames")]
    public IEnumerable<string> DomainNames { get; set; } = new List<string>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
