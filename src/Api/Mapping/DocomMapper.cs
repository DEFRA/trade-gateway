using TracesNT.WebServices;
using Trade.Gateway.Api.Contract.Certificate;

namespace Api.Mapping;

internal static class DocomMapper
{
    internal static DefraUNVTDDOCOMProfile Map(DocomCertificateType source, MappingContext context) =>
        new()
        {
            ExchangedDocument = SpsExchangedDocumentMapper.Map(source.SPSCertificate.SPSExchangedDocument, context),
            SpecifiedConsignment = SpsConsignmentMapper.Map(source.SPSCertificate.SPSConsignment, context),
            LaboratoryObservationResult = null,
            FollowUp = DocomFollowUpMapper.MapList(source.DocomFollowUp, context),
        };

    internal static DefraUNVTDDOCOMSummaryProfileItem Map(DocomCertificateQueryResultType source) =>
        new()
        {
            Id = source.ID,
            Created = source.CreateDateTime,
            Origin = source.CountryOfOrigin?.FirstOrDefault()?.Value ?? string.Empty,
            Destination = source.CountryOfDestination?.Value ?? string.Empty,
            Updated = source.UpdateDateTime,
        };

    internal static DefraUNVTDDOCOMSummaryProfile Map(FindDocomCertificateResultType source)
    {
        var results = source.DocomCertificateResult ?? [];

        return new()
        {
            Items = results.Select(Map).ToArray(),
            Offset = source.offset,
            PageSize = source.pageSize,
            HasMore = results.Length == source.pageSize,
        };
    }
}
