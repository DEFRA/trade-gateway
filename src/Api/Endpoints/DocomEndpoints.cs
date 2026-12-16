using Api.Contract;
using Api.Mapping;
using Api.Models;
using Api.Utils.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TracesNT.Services;
using Trade.Gateway.Api.Contract.Certificate;

namespace Api.Endpoints;

public static class DocomEndpoints
{
    public static void UseDocomEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("certificates/docoms/{id}", Get)
            .WithName("GetDocom")
            .WithSummary("Fetch a single DOCOM certificate by its identifier.")
            .WithDescription(
                "Returns the full DOCOM profile: consignment, parties and supporting documents. A draft "
                    + "certificate (statusCode 47) is not served and returns 404."
            )
            .Produces<DefraUNVTDDOCOMProfile>(200, MediaTypeAttribute.For<DefraUNVTDDOCOMProfile>())
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .ProducesProblem(StatusCodes.Status502BadGateway);

        app.MapGet("certificates/docoms", Find)
            .WithName("FindDocoms")
            .WithSummary("Search DOCOM certificates updated in a time window.")
            .WithDescription(
                "Returns a paged summary of DOCOM certificates updated between updatedFrom and "
                    + "updatedBefore (both UTC). Paginate with offset and pageSize; hasMore indicates "
                    + "whether there are more pages to follow. Certificates of every status are "
                    + "returned, including drafts (statusCode 47), which cannot be fetched individually."
            )
            .Produces<DefraUNVTDDOCOMSummaryProfile>(200, MediaTypeAttribute.For<DefraUNVTDDOCOMSummaryProfile>())
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .ProducesProblem(StatusCodes.Status502BadGateway);
    }

    /// <param name="id" example="CHEDA.GB.2024.1020304">Certificate reference of the DOCOM to fetch.</param>
    /// <param name="docomCertificateService">Reads the certificate from TracesNT.</param>
    /// <param name="loggerFactory">Creates the logger for the draft path.</param>
    /// <param name="acceptLanguage">Preferred language for returned names, as a BCP 47 language tag.</param>
    private static async Task<IResult> Get(
        string id,
        IDocomCertificateService docomCertificateService,
        ILoggerFactory loggerFactory,
        [FromHeader(Name = "Accept-Language")] string? acceptLanguage = null
    )
    {
        var languageCode = AcceptLanguageParser.GetPrimaryLanguageCode(acceptLanguage);
        var context = new MappingContext(languageCode);
        var certificate = await docomCertificateService.GetDocomCertificate(id, languageCode);
        if (certificate?.SPSCertificate == null)
            return DocomNotFound(id);

        if (DraftNotification.IsDraft(certificate.SPSCertificate))
        {
            DraftNotification.LogIgnored(loggerFactory, "DOCOM", id);
            return DocomNotFound(id);
        }

        return Results.Json(
            DocomMapper.Map(certificate, context),
            contentType: MediaTypeAttribute.For<DefraUNVTDDOCOMProfile>()
        );
    }

    /// <param name="query">Update window and paging options; see the query parameters.</param>
    /// <param name="docomCertificateService">Reads the certificates from TracesNT.</param>
    private static async Task<IResult> Find(
        [AsParameters] FindCertificatesRequest query,
        [FromServices] IDocomCertificateService docomCertificateService
    )
    {
        var certificates = await docomCertificateService.FindDocomCertificates(
            query.UpdatedFrom!.Value.UtcDateTime,
            query.UpdatedBefore!.Value.UtcDateTime,
            query.Offset!.Value,
            query.PageSize!.Value,
            query.AcceptLanguage!
        );
        return Results.Json(
            DocomMapper.Map(certificates.FindDocomCertificateResponse1),
            contentType: MediaTypeAttribute.For<DefraUNVTDDOCOMSummaryProfile>()
        );
    }

    private static IResult DocomNotFound(string id) =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Docom certificate '{id}' was not found.");
}
