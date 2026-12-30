using ApifreaksApi;
using ApifreaksApi.Test.Utils;
using NUnit.Framework;

namespace ApifreaksApi.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class BulkDomainAvailabilityCheckV2Test : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "domainNames": [
                "domainNames",
                "domainNames"
              ]
            }
            """;

        const string mockResponse = """
            {
              "bulk_domain_availability_response": [
                {
                  "domain": "domain",
                  "availability": "AVAILABLE",
                  "lifecycle_stage": "registered",
                  "expiry_date": "2023-01-15",
                  "domain_status": [
                    "domain_status",
                    "domain_status"
                  ],
                  "status": true,
                  "message": "message"
                },
                {
                  "domain": "domain",
                  "availability": "AVAILABLE",
                  "lifecycle_stage": "registered",
                  "expiry_date": "2023-01-15",
                  "domain_status": [
                    "domain_status",
                    "domain_status"
                  ],
                  "status": true,
                  "message": "message"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/domain/availability")
                    .WithParam("apiKey", "apiKey")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BulkDomainAvailabilityCheckV2Async(
            new BulkDomainAvailabilityCheckV2Request
            {
                ApiKey = "apiKey",
                DomainNames = new List<string>() { "domainNames", "domainNames" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "domainNames": [
                "domainNames"
              ]
            }
            """;

        const string mockResponse = """
            {
              "bulk_domain_availability_response": [
                {
                  "domain": "domain",
                  "availability": "AVAILABLE",
                  "lifecycle_stage": "registered",
                  "expiry_date": "2023-01-15",
                  "domain_status": [
                    "domain_status"
                  ],
                  "status": true,
                  "message": "message"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/domain/availability")
                    .WithParam("apiKey", "apiKey")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BulkDomainAvailabilityCheckV2Async(
            new BulkDomainAvailabilityCheckV2Request
            {
                ApiKey = "apiKey",
                DomainNames = new List<string>() { "domainNames" },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
