namespace ApifreaksApi;

/// <summary>
/// This exception type will be thrown for any non-2XX API responses.
/// </summary>
[Serializable]
public class BadGatewayError(BadGatewayErrorBody body, ApifreaksApi.RawResponse? rawResponse = null)
    : ApifreaksApiApiException("BadGatewayError", 502, body, rawResponse: rawResponse)
{
    /// <summary>
    /// The body of the response that triggered the exception.
    /// </summary>
    public new BadGatewayErrorBody Body => body;
}
