using TracesNT.WebServices;
using Trade.Gateway.Api.Contract.Certificate;

namespace Api.Mapping;

internal static class SpsReferencedDocumentMapper
{
    // TRACES identifies a stored attachment as "uri:documentid:{documentId}".
    private const string DocumentIdUriPrefix = "uri:documentid:";

    internal static ReferencedDocument Map(SPSReferencedDocumentType source, MappingContext context) =>
        new()
        {
            TypeCode = source.TypeCode?.Value.XmlEnumCode(),
            UrlId = source.TypeCode?.listID.ToCodelistUri(),
            RelationshipTypeCode = source.RelationshipTypeCode?.Value.XmlEnumCode(),
            Identifier = source.ID?.Value,
            AttachmentBinaryObject = source
                .AttachmentBinaryObject?.Select(attachment => MapAttachment(attachment, context))
                .ToList()
                .NullIfEmpty(),
            Information = source.Information?.Value is { } info ? [info] : null,
        };

    internal static List<ReferencedDocument>? MapList(SPSReferencedDocumentType[]? source, MappingContext context) =>
        source?.Select(s => Map(s, context)).ToList().NullIfEmpty();

    private static AttachmentBinaryObject MapAttachment(BinaryObjectType source, MappingContext context)
    {
        var documentId = DocumentId(source.uri);
        return new()
        {
            Format = source.format,
            MimeCode = source.mimeCode,
            // A stored file is served through this gateway, never by its TRACES reference; a plain
            // link (such as the TRACES certificate page) is passed through as it is.
            Uri = documentId is null ? source.uri : context.AttachmentUri?.Invoke(documentId),
            DocumentId = documentId,
            Filename = source.filename,
        };
    }

    private static string? DocumentId(string? uri) =>
        uri is not null
        && uri.StartsWith(DocumentIdUriPrefix, StringComparison.OrdinalIgnoreCase)
        && uri.Length > DocumentIdUriPrefix.Length
            ? uri[DocumentIdUriPrefix.Length..]
            : null;
}
