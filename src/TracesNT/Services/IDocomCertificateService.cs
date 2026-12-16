using TracesNT.WebServices;

namespace TracesNT.Services;

public interface IDocomCertificateService
{
    Task<DocomCertificateType?> GetDocomCertificate(string id, string languageCode);

    Task<FindDocomCertificateResponse> FindDocomCertificates(
        DateTime after,
        DateTime before,
        int offset,
        int pageSize,
        string languageCode
    );
}
