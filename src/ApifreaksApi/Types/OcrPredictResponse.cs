using ApifreaksApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;

namespace ApifreaksApi;

/// <summary>
/// The text read from the files sent.
/// </summary>
[Serializable]
public record OcrPredictResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// One entry for each image, page, file or zone sent, in the order sent. By default each entry is a string, with line breaks as \n and tables as HTML. With new_line=1 each entry is an array of strings, one for each line. For a text CAPTCHA the string is the code.
    /// </summary>
    [JsonPropertyName("OCRText")]
    public IEnumerable<OneOf<string, IEnumerable<string>>> OcrText { get; set; } =
        new List<OneOf<string, IEnumerable<string>>>();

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
