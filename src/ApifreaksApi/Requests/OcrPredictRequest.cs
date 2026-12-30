using ApifreaksApi.Core;
using global::System.Text.Json.Serialization;

namespace ApifreaksApi;

[Serializable]
public record OcrPredictRequest
{
    /// <summary>
    /// Your API key
    /// </summary>
    [JsonIgnore]
    public required string ApiKey { get; set; }

    /// <summary>
    /// `ocr-v1` is the general model for documents and photos (250 credits per request). `mini-ocr-v1` reads text CAPTCHAs (150 credits per request) and does not take PDFs, `page_range` or `zone`.
    /// </summary>
    [JsonIgnore]
    public required OcrPredictRequestModel Model { get; set; }

    /// <summary>
    /// URL of the image or PDF to read. Required when no `file` is sent.
    /// </summary>
    [JsonIgnore]
    public string? Url { get; set; }

    /// <summary>
    /// The pages of a PDF to read, as single pages, ranges or both separated by commas, such as `1,3,5-10`, or `allpages`. Only for PDFs sent to `ocr-v1`.
    /// </summary>
    [JsonIgnore]
    public string? PageRange { get; set; }

    /// <summary>
    /// The areas of a single image to read, in pixels, as `top:left:height:width` from the top-left corner. Separate several zones with commas. Only for single images sent to `ocr-v1`.
    /// </summary>
    [JsonIgnore]
    public string? Zone { get; set; }

    /// <summary>
    /// Set to 1 to split the text of each file into one string per line.
    /// </summary>
    [JsonIgnore]
    public int? NewLine { get; set; }

    public FileParameter? File { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
