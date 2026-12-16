using System.ServiceModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TracesNT.Exceptions;
using TracesNT.Extensions;
using TracesNT.WebServices;

namespace TracesNT.Services
{
    public class DocomCertificateService(
        DocomCertificateRetrievalPortClient docomCertificatePort,
        ILogger<DocomCertificateService> logger,
        IOptionsMonitor<TracesNtCredentials> credentials
    ) : IDocomCertificateService
    {
        private readonly TracesNtCredentials _credentials = credentials.Get(TracesNtCredentialKeys.Default);

        // Same statuses as CHED: the subset that applies to DOCOM has not been confirmed.
        private static readonly StatusCodeType[] NonDraftStatuses =
        [
            new() { Value = StatusCodeContentType.Item1 }, // 1 New
            new() { Value = StatusCodeContentType.Item35 }, // 35 Authorized for onward travel
            new() { Value = StatusCodeContentType.Item411 }, // 41 Rejected
            new() { Value = StatusCodeContentType.Item42 }, // 42 Decision signed as in progress
            new() { Value = StatusCodeContentType.Item44 }, // 44 Replaced
            new() { Value = StatusCodeContentType.Item55 }, // 55 Deleted
            new() { Value = StatusCodeContentType.Item64 }, // 64 Cancelled
            new() { Value = StatusCodeContentType.Item68 }, // 68 Split
            new() { Value = StatusCodeContentType.Item70 }, // 70 Validated
            new() { Value = StatusCodeContentType.Item97 }, // 97 Authorized for onward transportation
            new() { Value = StatusCodeContentType.Item99 }, // 99 Authorized for transit
            new() { Value = StatusCodeContentType.Item122 }, // 122 Partially rejected
            new() { Value = StatusCodeContentType.Item124 }, // 124 Authorized for transfer
            new() { Value = StatusCodeContentType.Item146 }, // 146 Authorized for transhipment
        ];

        public async Task<DocomCertificateType?> GetDocomCertificate(string id, string languageCode)
        {
            try
            {
                var certificateResponse = await docomCertificatePort.getDocomCertificateAsync(
                    new SecurityHeaderType(),
                    _credentials.WebServiceClientId,
                    languageCode.ToIso2AlphaLanguageCodeContentType(),
                    [],
                    new GetDocomCertificateRequestType { ID = id }
                );

                return certificateResponse?.GetDocomCertificateResponse1;
            }
            catch (FaultException<DocomCertificateNotFoundExceptionType> ex)
            {
                logger.LogInformation(ex, "DOCOM certificate not found {Id}", id);
                return null;
            }
            catch (FaultException<DocomCertificatePermissionDeniedExceptionType> ex)
            {
                logger.LogInformation(ex, "Permission denied for DOCOM certificate {Id}", id);
                throw new PermissionDeniedException(id, ex);
            }
            catch (FaultException ex)
                when (ex.Code.IsSenderFault
                    && ex.Message.Contains("SAXException", StringComparison.InvariantCultureIgnoreCase)
                )
            {
                throw new InvalidSoapException($"Traces SOAP bad request for Docom certificate id {id}", ex);
            }
            catch (Exception ex)
            {
                throw new TracesCommunicationException("An error occurred calling the Traces web service", ex);
            }
        }

        public async Task<FindDocomCertificateResponse> FindDocomCertificates(
            DateTime after,
            DateTime before,
            int offset,
            int pageSize,
            string languageCode
        )
        {
            var language = Enum.TryParse<ISO2AlphaLanguageCodeContentType>(languageCode, out var parsed)
                ? parsed
                : ISO2AlphaLanguageCodeContentType.en;

            try
            {
                var response = await docomCertificatePort.findDocomCertificateAsync(
                    new SecurityHeaderType(),
                    _credentials.WebServiceClientId,
                    language,
                    [],
                    new FindDocomCertificateRequestType
                    {
                        Status = NonDraftStatuses,
                        offset = offset,
                        pageSize = pageSize,
                        UpdateDateTimeRange = new DateTimeRange() { From = after, To = before },
                    }
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new TracesCommunicationException("An error occurred calling the Traces web service", ex);
            }
        }
    }
}
