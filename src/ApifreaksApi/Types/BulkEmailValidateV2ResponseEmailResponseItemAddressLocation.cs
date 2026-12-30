using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

/// <summary>
/// Geolocation data for the IP address.
/// </summary>
[Serializable]
public record BulkEmailValidateV2ResponseEmailResponseItemAddressLocation : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// City or municipality of the IP address.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>
    /// District, neighborhood or sub-municipal division. Not included for every IP.
    /// </summary>
    [JsonPropertyName("district")]
    public string? District { get; set; }

    /// <summary>
    /// Postal or ZIP code of the location.
    /// </summary>
    [JsonPropertyName("zipcode")]
    public string? Zipcode { get; set; }

    /// <summary>
    /// State, province or first-level administrative division.
    /// </summary>
    [JsonPropertyName("state_prov")]
    public string? StateProv { get; set; }

    /// <summary>
    /// Common country name in English.
    /// </summary>
    [JsonPropertyName("country_name")]
    public string? CountryName { get; set; }

    /// <summary>
    /// Official country name.
    /// </summary>
    [JsonPropertyName("country_name_official")]
    public string? CountryNameOfficial { get; set; }

    /// <summary>
    /// Two-letter country code (ISO 3166-1 alpha-2).
    /// </summary>
    [JsonPropertyName("country_code2")]
    public string? CountryCode2 { get; set; }

    /// <summary>
    /// Three-letter country code (ISO 3166-1 alpha-3).
    /// </summary>
    [JsonPropertyName("country_code3")]
    public string? CountryCode3 { get; set; }

    /// <summary>
    /// Continent name.
    /// </summary>
    [JsonPropertyName("continent_name")]
    public string? ContinentName { get; set; }

    /// <summary>
    /// Two-letter continent code.
    /// </summary>
    [JsonPropertyName("continent_code")]
    public string? ContinentCode { get; set; }

    /// <summary>
    /// Precision radius of the geolocation. Not included for every IP.
    /// </summary>
    [JsonPropertyName("accuracy_radius")]
    public string? AccuracyRadius { get; set; }

    /// <summary>
    /// Confidence in the geolocation accuracy. Not included for every IP.
    /// </summary>
    [JsonPropertyName("confidence")]
    public string? Confidence { get; set; }

    /// <summary>
    /// Whether the country is a member of the European Union.
    /// </summary>
    [JsonPropertyName("is_eu")]
    public bool? IsEu { get; set; }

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
