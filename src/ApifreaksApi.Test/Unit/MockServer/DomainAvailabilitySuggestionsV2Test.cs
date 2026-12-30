using ApifreaksApi;
using ApifreaksApi.Test.Utils;
using NUnit.Framework;

namespace ApifreaksApi.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class DomainAvailabilitySuggestionsV2Test : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "domain": "domain",
              "availability": "AVAILABLE",
              "lifecycle_stage": "registered",
              "expiry_date": "2023-01-15",
              "domain_status": [
                "domain_status",
                "domain_status"
              ],
              "message": "message"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/domain/availability/suggestions")
                    .WithParam("apiKey", "apiKey")
                    .WithParam("domain", "domain")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.DomainAvailabilitySuggestionsV2Async(
            new DomainAvailabilitySuggestionsV2Request { ApiKey = "apiKey", Domain = "domain" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "domain": "domain",
              "availability": "AVAILABLE",
              "lifecycle_stage": "registered",
              "expiry_date": "2023-01-15",
              "domain_status": [
                "domain_status"
              ],
              "message": "message"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/domain/availability/suggestions")
                    .WithParam("apiKey", "apiKey")
                    .WithParam("domain", "domain")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.DomainAvailabilitySuggestionsV2Async(
            new DomainAvailabilitySuggestionsV2Request { ApiKey = "apiKey", Domain = "domain" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
