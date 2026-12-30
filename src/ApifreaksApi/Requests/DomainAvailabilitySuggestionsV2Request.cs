using ApifreaksApi.Core;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record DomainAvailabilitySuggestionsV2Request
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
    public DomainAvailabilitySuggestionsV2RequestFormat? Format { get; set; }

    /// <summary>
    /// Domain name to check and build suggestions from. Uppercase letters and surrounding spaces are accepted. A full URL or subdomain is reduced to the registrable domain, and internationalised names are returned in Punycode.
    /// </summary>
    [JsonIgnore]
    public required string Domain { get; set; }

    /// <summary>
    /// Data source: dns (default) or whois. The value must be lowercase. whois can also return expiry_date and domain_status, and the two sources can disagree on availability itself: a name dns reports as AVAILABLE can be UNAVAILABLE in whois.
    /// </summary>
    [JsonIgnore]
    public DomainAvailabilitySuggestionsV2RequestSource? Source { get; set; }

    /// <summary>
    /// Omit it, or send true, to get an array of suggested domains. Any other value (false, 0, an empty string) returns a single result for exactly the given domain.
    /// </summary>
    [JsonIgnore]
    public bool? Sug { get; set; }

    /// <summary>
    /// Number of suggestions, a whole number from 1 to 100. At least 5 are returned for lower values. 0, negative, decimal or non-numeric values and values over 100 return 400.
    /// </summary>
    [JsonIgnore]
    public int? Count { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
