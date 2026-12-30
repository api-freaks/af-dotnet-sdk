using ApifreaksApi.Core;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record DomainAvailabilityCheckV2Request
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
    public DomainAvailabilityCheckV2RequestFormat? Format { get; set; }

    /// <summary>
    /// Domain name to check. Uppercase letters and surrounding spaces are accepted. A full URL or subdomain is reduced to the registrable domain, and internationalised names are returned in Punycode.
    /// </summary>
    [JsonIgnore]
    public required string Domain { get; set; }

    /// <summary>
    /// Data source: dns (default) or whois. The value must be lowercase. whois can also return expiry_date and domain_status, and the two sources can disagree on availability itself: a name dns reports as AVAILABLE can be UNAVAILABLE in whois.
    /// </summary>
    [JsonIgnore]
    public DomainAvailabilityCheckV2RequestSource? Source { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
