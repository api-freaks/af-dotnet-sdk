using ApifreaksApi;
using ApifreaksApi.Test.Utils;
using NUnit.Framework;

namespace ApifreaksApi.Test.Unit.MockServer;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class BulkEmailValidateV2Test : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "emailData": [
                {
                  "email": "email"
                },
                {
                  "email": "email"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "emailResponse": [
                {
                  "success": true,
                  "email": "email",
                  "name": "name",
                  "status": "valid",
                  "validSyntax": true,
                  "reason": "accepted_email",
                  "message": "message",
                  "riskScore": 100,
                  "riskLevel": "low",
                  "domain": {
                    "name": "name",
                    "validDomain": true,
                    "disposable": true,
                    "spam": true,
                    "free": true,
                    "alias": true,
                    "aliasType": "free"
                  },
                  "account": {
                    "role": true,
                    "fullMailBox": true
                  },
                  "dns": {
                    "mxRecord": [
                      "mxRecord",
                      "mxRecord"
                    ],
                    "aRecord": [
                      "aRecord",
                      "aRecord"
                    ]
                  },
                  "ip": "ip",
                  "address": {
                    "validIpAddress": true,
                    "location": {
                      "city": "city",
                      "district": "district",
                      "zipcode": "zipcode",
                      "state_prov": "state_prov",
                      "country_name": "country_name",
                      "country_name_official": "country_name_official",
                      "country_code2": "country_code2",
                      "country_code3": "country_code3",
                      "continent_name": "continent_name",
                      "continent_code": "continent_code",
                      "accuracy_radius": "accuracy_radius",
                      "confidence": "confidence",
                      "is_eu": true
                    },
                    "security": {
                      "threat_score": 1,
                      "is_tor": true,
                      "is_proxy": true,
                      "proxy_type": "proxy_type",
                      "proxy_provider": "proxy_provider",
                      "is_anonymous": true,
                      "is_known_attacker": true,
                      "is_spam": true,
                      "is_bot": true,
                      "is_cloud_provider": true,
                      "cloud_provider": "cloud_provider"
                    }
                  }
                },
                {
                  "success": true,
                  "email": "email",
                  "name": "name",
                  "status": "valid",
                  "validSyntax": true,
                  "reason": "accepted_email",
                  "message": "message",
                  "riskScore": 100,
                  "riskLevel": "low",
                  "domain": {
                    "name": "name",
                    "validDomain": true,
                    "disposable": true,
                    "spam": true,
                    "free": true,
                    "alias": true,
                    "aliasType": "free"
                  },
                  "account": {
                    "role": true,
                    "fullMailBox": true
                  },
                  "dns": {
                    "mxRecord": [
                      "mxRecord",
                      "mxRecord"
                    ],
                    "aRecord": [
                      "aRecord",
                      "aRecord"
                    ]
                  },
                  "ip": "ip",
                  "address": {
                    "validIpAddress": true,
                    "location": {
                      "city": "city",
                      "district": "district",
                      "zipcode": "zipcode",
                      "state_prov": "state_prov",
                      "country_name": "country_name",
                      "country_name_official": "country_name_official",
                      "country_code2": "country_code2",
                      "country_code3": "country_code3",
                      "continent_name": "continent_name",
                      "continent_code": "continent_code",
                      "accuracy_radius": "accuracy_radius",
                      "confidence": "confidence",
                      "is_eu": true
                    },
                    "security": {
                      "threat_score": 1,
                      "is_tor": true,
                      "is_proxy": true,
                      "proxy_type": "proxy_type",
                      "proxy_provider": "proxy_provider",
                      "is_anonymous": true,
                      "is_known_attacker": true,
                      "is_spam": true,
                      "is_bot": true,
                      "is_cloud_provider": true,
                      "cloud_provider": "cloud_provider"
                    }
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/email-validation/bulk")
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

        var response = await Client.BulkEmailValidateV2Async(
            new BulkEmailValidateV2Request
            {
                ApiKey = "apiKey",
                EmailData = new List<BulkEmailValidateV2RequestEmailDataItem>()
                {
                    new BulkEmailValidateV2RequestEmailDataItem
                    {
                        Email = "email",
                        Name = null,
                        Ip = null,
                    },
                    new BulkEmailValidateV2RequestEmailDataItem
                    {
                        Email = "email",
                        Name = null,
                        Ip = null,
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "emailData": [
                {
                  "email": "email"
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "emailResponse": [
                {
                  "success": true,
                  "email": "email",
                  "name": "name",
                  "status": "valid",
                  "validSyntax": true,
                  "reason": "accepted_email",
                  "message": "message",
                  "riskScore": 1,
                  "riskLevel": "low",
                  "domain": {
                    "name": "name",
                    "validDomain": true,
                    "alias": true
                  },
                  "account": {
                    "role": true
                  },
                  "ip": "ip"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2.0/email-validation/bulk")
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

        var response = await Client.BulkEmailValidateV2Async(
            new BulkEmailValidateV2Request
            {
                ApiKey = "apiKey",
                EmailData = new List<BulkEmailValidateV2RequestEmailDataItem>()
                {
                    new BulkEmailValidateV2RequestEmailDataItem { Email = "email" },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
