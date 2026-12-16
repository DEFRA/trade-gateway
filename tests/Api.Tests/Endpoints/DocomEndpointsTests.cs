using System.Net;
using Api.Contract;
using Refit;
using Trade.Gateway.Api.Contract.Certificate;
using WireMock.ResponseBuilders;

namespace Api.Tests.Endpoints;

[Collection(IntegrationTestCollection.Name)]
public class DocomEndpointsTests(TradeGatewayWebApplicationFactory factory)
{
    private const string GetDocomCertificateSoapAction = "\"getDocomCertificate\"";
    private const string FindDocomCertificateSoapAction = "\"findDocomCertificate\"";

    [Fact]
    public async Task Get_ReturnsMappedDefraUNVTDDOCOMProfile()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    GetDocomCertificateSoapAction,
                    "/*[local-name() = 'GetDocomCertificateRequest']/*[local-name() = 'ID' and text()]"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithCallback(async _ =>
                        await SoapUtilities.CreateResponseFromResource(
                            HttpStatusCode.OK,
                            "Api.Tests.Samples.DOCOM.GetDocomCertificateResponse.xml"
                        )
                    )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("GB123", TestContext.Current.CancellationToken);
        await Verify(response.Content);
    }

    [Fact]
    public async Task Get_WhenDocomIsDraft_ReturnsNotFound()
    {
        SoapUtilities.StubDraftCertificate(
            factory.WireMockServer,
            GetDocomCertificateSoapAction,
            "/*[local-name() = 'GetDocomCertificateRequest']" + "/*[local-name() = 'ID' and text() = 'DRAFTDOCOM']",
            "Api.Tests.Samples.DOCOM.GetDocomCertificateResponse.xml"
        );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("DRAFTDOCOM", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_WhenTracesReturnsInvalidSoapFault_ReturnsInternalServerError()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    GetDocomCertificateSoapAction,
                    "/*[local-name() = 'GetDocomCertificateRequest']/*[local-name() = 'ID' and text() = 'BADSOAP']"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithCallback(_ =>
                        SoapUtilities.StubResponseMessage(
                            HttpStatusCode.InternalServerError,
                            """
                            <?xml version="1.0" encoding="utf-8"?>
                            <s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
                              <s:Body>
                                <s:Fault>
                                  <faultcode>s:Client</faultcode>
                                  <faultstring>SAXException: invalid request</faultstring>
                                </s:Fault>
                              </s:Body>
                            </s:Envelope>
                            """
                        )
                    )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("BADSOAP", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_WhenTracesCommunicationFails_ReturnsBadGateway()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    GetDocomCertificateSoapAction,
                    "/*[local-name() = 'GetDocomCertificateRequest']/*[local-name() = 'ID' and text() = 'COMMFAIL']"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode((int)HttpStatusCode.BadGateway)
                    .WithHeader("Content-Type", "text/plain; charset=utf-8")
                    .WithBody("upstream failed")
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("COMMFAIL", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_WhenTracesReturnsNotFoundFault_ReturnsNotFound()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    GetDocomCertificateSoapAction,
                    "/*[local-name() = 'GetDocomCertificateRequest']/*[local-name() = 'ID' and text() = 'MISSING']"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithCallback(_ =>
                        SoapUtilities.StubResponseMessage(
                            HttpStatusCode.InternalServerError,
                            """
                            <?xml version="1.0" encoding="utf-8"?>
                            <s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
                              <s:Body>
                                <s:Fault>
                                  <faultcode>s:Client</faultcode>
                                  <faultstring>Certificate not found</faultstring>
                                  <detail>
                                    <DocomCertificateNotFoundException xmlns="http://ec.europa.eu/tracesnt/certificate/docom/retrieval/v1">
                                      <CertificateIdentifier>MISSING</CertificateIdentifier>
                                    </DocomCertificateNotFoundException>
                                  </detail>
                                </s:Fault>
                              </s:Body>
                            </s:Envelope>
                            """
                        )
                    )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("MISSING", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
        await Verify((response.Error as ValidationApiException)?.Content);
    }

    [Fact]
    public async Task Get_WhenTracesReturnsPermissionDeniedFault_ReturnsForbidden()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    GetDocomCertificateSoapAction,
                    "/*[local-name() = 'GetDocomCertificateRequest']/*[local-name() = 'ID' and text() = 'FORBIDDEN']"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithCallback(_ =>
                        SoapUtilities.StubResponseMessage(
                            HttpStatusCode.InternalServerError,
                            """
                            <?xml version="1.0" encoding="utf-8"?>
                            <s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
                              <s:Body>
                                <s:Fault>
                                  <faultcode>s:Client</faultcode>
                                  <faultstring>Permission denied</faultstring>
                                  <detail>
                                    <DocomCertificatePermissionDeniedException xmlns="http://ec.europa.eu/tracesnt/certificate/docom/retrieval/v1">
                                      <CertificateIdentifier>FORBIDDEN</CertificateIdentifier>
                                    </DocomCertificatePermissionDeniedException>
                                  </detail>
                                </s:Fault>
                              </s:Body>
                            </s:Envelope>
                            """
                        )
                    )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.GetDocomCertification("FORBIDDEN", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
    }

    [Fact]
    public async Task Find_AsksTracesForTheNonDraftStatusesOnly()
    {
        string? requestBody = null;
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    FindDocomCertificateSoapAction,
                    "/*[local-name() = 'FindDocomCertificateRequest']"
                )
            )
            .RespondWith(
                SoapUtilities.CaptureRequestAndRespond(
                    "Api.Tests.Samples.DOCOM.FindDocomCertificateResponse.xml",
                    body => requestBody = body
                )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.FindDocomUpdates(
            new DateTime(2002, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            10,
            0,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            ["1", "35", "41", "42", "44", "55", "64", "68", "70", "97", "99", "122", "124", "146"],
            SoapUtilities.StatusCodesInEnvelope(requestBody!)
        );
    }

    [Fact]
    public async Task Find_WhenOffsetIsLessThanZero_ReturnsBadRequest()
    {
        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");

        var response = await client.FindDocomUpdates(
            new DateTimeOffset(2002, 10, 28, 0, 0, 0, TimeSpan.Zero),
            new DateTime(2026, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            10,
            -1,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
        await Verify((response.Error as ValidationApiException)?.Content);
    }

    [Fact]
    public async Task Find_WhenValidRequest_AndNoOptionalParameters_ReturnsOk()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    FindDocomCertificateSoapAction,
                    "/*[local-name() = 'FindDocomCertificateRequest']"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithCallback(async _ =>
                        await SoapUtilities.CreateResponseFromResource(
                            HttpStatusCode.OK,
                            "Api.Tests.Samples.DOCOM.FindDocomCertificateResponse.xml"
                        )
                    )
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.FindDocomUpdates(
            new DateTime(2002, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            10,
            0,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            MediaTypeAttribute.For<DefraUNVTDDOCOMSummaryProfile>(),
            response.ContentHeaders?.ContentType?.MediaType
        );
        await Verify(response.Content);
    }

    [Fact]
    public async Task Find_WhenTracesCommunicationFails_ReturnsBadGateway()
    {
        factory
            .WireMockServer.Given(
                SoapUtilities.CreateSoapRequestInterceptor(
                    FindDocomCertificateSoapAction,
                    "/*[local-name() = 'FindDocomCertificateRequest']"
                        + "/*[local-name() = 'UpdateDateTimeRange']"
                        + "/*[local-name() = 'From' and contains(text(), '1999')]"
                )
            )
            .RespondWith(
                Response
                    .Create()
                    .WithStatusCode((int)HttpStatusCode.BadGateway)
                    .WithHeader("Content-Type", "text/plain; charset=utf-8")
                    .WithBody("upstream failed")
            );

        var client = await factory.CreateClientForPrincipalAsync("test-docom-reader");
        var response = await client.FindDocomUpdates(
            new DateTime(1999, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 28, 0, 0, 0, DateTimeKind.Utc),
            10,
            0,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.ContentHeaders?.ContentType?.MediaType);
    }
}
