using Api.Mapping;
using AwesomeAssertions;
using TracesNT.WebServices;

namespace Api.Tests.Mapping;

public class SpsReferencedDocumentMapperTests
{
    private static readonly MappingContext s_context = new("en");

    [Fact]
    public void Map_ExtractsXmlEnumCodeForTypeCode()
    {
        var source = new SPSReferencedDocumentType
        {
            TypeCode = new DocumentCodeType { Value = DocumentNameCodeContentType.Item856 },
            ID = new IDType { Value = "REF-001" },
        };

        var result = SpsReferencedDocumentMapper.Map(source, s_context);

        result.TypeCode.Should().Be("856");
        result.Identifier.Should().Be("REF-001");
    }

    [Fact]
    public void Map_SingleInformation_WrapsInList()
    {
        var source = new SPSReferencedDocumentType { Information = new TextType { Value = "Some info" } };

        var result = SpsReferencedDocumentMapper.Map(source, s_context);

        result.Information.Should().ContainSingle().Which.Should().Be("Some info");
    }

    [Fact]
    public void Map_TypeCode_AlsoCarriesCodelistUri()
    {
        var source = new SPSReferencedDocumentType
        {
            TypeCode = new DocumentCodeType { Value = DocumentNameCodeContentType.Item856, listID = "document_type" },
        };

        var result = SpsReferencedDocumentMapper.Map(source, s_context);

        result.TypeCode.Should().Be("856");
        result.UrlId.Should().Be("https://traces-codelists.ec.europa.eu/document_type");
    }

    [Fact]
    public void Map_NullInformation_ReturnsNullList()
    {
        var result = SpsReferencedDocumentMapper.Map(new SPSReferencedDocumentType(), s_context);

        result.Information.Should().BeNull();
    }

    [Fact]
    public void Map_NoAttachments_ReturnsNullList()
    {
        SpsReferencedDocumentMapper
            .Map(new SPSReferencedDocumentType(), s_context)
            .AttachmentBinaryObject.Should()
            .BeNull();
    }

    [Fact]
    public void Map_DocumentIdAttachment_UsesGatewayUriAndDocumentId()
    {
        var context = new MappingContext("en", documentId => $"/certificates/cheds/CHED-1/attachments/{documentId}");
        var source = new SPSReferencedDocumentType
        {
            AttachmentBinaryObject =
            [
                new BinaryObjectType { uri = "uri:documentid:817708", filename = "blank_single_page.pdf" },
            ],
        };

        var attachment = SpsReferencedDocumentMapper
            .Map(source, context)
            .AttachmentBinaryObject.Should()
            .ContainSingle()
            .Subject;

        attachment.Uri.Should().Be("/certificates/cheds/CHED-1/attachments/817708");
        attachment.DocumentId.Should().Be("817708");
        attachment.Filename.Should().Be("blank_single_page.pdf");
    }

    [Fact]
    public void Map_DocumentIdAttachment_WithoutGatewayUri_OmitsUri()
    {
        var source = new SPSReferencedDocumentType
        {
            AttachmentBinaryObject = [new BinaryObjectType { uri = "uri:documentid:42", filename = "file.pdf" }],
        };

        var attachment = SpsReferencedDocumentMapper
            .Map(source, s_context)
            .AttachmentBinaryObject.Should()
            .ContainSingle()
            .Subject;

        attachment.Uri.Should().BeNull();
        attachment.DocumentId.Should().Be("42");
        attachment.Filename.Should().Be("file.pdf");
    }

    [Fact]
    public void Map_LinkAttachment_PassesUriThrough()
    {
        var context = new MappingContext("en", documentId => $"/attachments/{documentId}");
        var source = new SPSReferencedDocumentType
        {
            AttachmentBinaryObject =
            [
                new BinaryObjectType
                {
                    format = "url",
                    mimeCode = "text/url",
                    uri = "https://webgate.acceptance.ec.europa.eu/tracesnt/certificate/ched/CHEDA.XI.2026.0000213",
                },
            ],
        };

        var attachment = SpsReferencedDocumentMapper
            .Map(source, context)
            .AttachmentBinaryObject.Should()
            .ContainSingle()
            .Subject;

        attachment.Format.Should().Be("url");
        attachment.MimeCode.Should().Be("text/url");
        attachment
            .Uri.Should()
            .Be("https://webgate.acceptance.ec.europa.eu/tracesnt/certificate/ched/CHEDA.XI.2026.0000213");
        attachment.DocumentId.Should().BeNull();
    }

    [Fact]
    public void Map_MultipleAttachments_KeepsAllInOrder()
    {
        var context = new MappingContext("en", documentId => $"/attachments/{documentId}");
        var source = new SPSReferencedDocumentType
        {
            AttachmentBinaryObject =
            [
                new BinaryObjectType { uri = "uri:documentid:1", filename = "a.pdf" },
                new BinaryObjectType { uri = "uri:documentid:2", filename = "b.pdf" },
            ],
        };

        SpsReferencedDocumentMapper
            .Map(source, context)
            .AttachmentBinaryObject.Should()
            .SatisfyRespectively(
                first => first.Uri.Should().Be("/attachments/1"),
                second => second.Uri.Should().Be("/attachments/2")
            );
    }
}
