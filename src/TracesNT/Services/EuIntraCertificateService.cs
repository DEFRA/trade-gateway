using System.ServiceModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TracesNT.Exceptions;
using TracesNT.Extensions;
using TracesNT.WebServices;

namespace TracesNT.Services
{
    public class EuIntraCertificateService(
        EuIntraCertificatePortClient euIntraCertificatePort,
        ILogger<EuIntraCertificateService> logger,
        IOptionsMonitor<TracesNtCredentials> credentials
    ) : IEuIntraCertificateService
    {
        private readonly TracesNtCredentials _credentials = credentials.Get(TracesNtCredentialKeys.Default);

        private static readonly StatusCodeType[] NonDraftStatuses =
        [
            new() { Value = StatusCodeContentType.Item1 }, // 1 New
            new() { Value = StatusCodeContentType.Item411 }, // 41 Rejected
            new() { Value = StatusCodeContentType.Item42 }, // 42 In progress
            new() { Value = StatusCodeContentType.Item44 }, // 44 Replaced
            new() { Value = StatusCodeContentType.Item55 }, // 55 Deleted
            new() { Value = StatusCodeContentType.Item64 }, // 64 Cancelled
            new() { Value = StatusCodeContentType.Item70 }, // 70 Validated
        ];

        public async Task<EuIntraCertificateType?> GetEuIntraCertificate(string id, string languageCode)
        {
            try
            {
                var certificateResponse = await euIntraCertificatePort.getEuIntraCertificateAsync(
                    new SecurityHeaderType(),
                    _credentials.WebServiceClientId,
                    languageCode.ToIso2AlphaLanguageCodeContentType(),
                    [],
                    new GetEuIntraCertificateRequestType { ID = id }
                );

                return certificateResponse?.GetEuIntraCertificateResponse1;
            }
            catch (FaultException<EuIntraCertificateNotFoundExceptionType> ex)
            {
                logger.LogInformation(ex, "Certificate not found {Id}", id);
                return null;
            }
            catch (FaultException<EuIntraCertificatePermissionDeniedExceptionType> ex)
            {
                logger.LogInformation(ex, "Permission denied for certificate {Id}", id);
                throw new PermissionDeniedException(id, ex);
            }
            catch (FaultException ex)
                when (ex.Code.IsSenderFault
                    && ex.Message.Contains("SAXException", StringComparison.InvariantCultureIgnoreCase)
                )
            {
                throw new InvalidSoapException($"Traces SOAP bad request for Intra certificate id {id}", ex);
            }
            catch (Exception ex)
            {
                throw new TracesCommunicationException("An error occurred calling the Traces web service", ex);
            }
        }

        public async Task<FindEuIntraCertificateResponse> FindEuIntraCertificates(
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
                var response = await euIntraCertificatePort.findEuIntraCertificateAsync(
                    new SecurityHeaderType(),
                    _credentials.WebServiceClientId,
                    language,
                    [],
                    new FindEuIntraCertificateRequestType()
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
