using Api.Mapping;
using AwesomeAssertions;
using TracesNT.WebServices;

namespace Api.Tests.Mapping;

public class DocomMapperTests
{
    [Fact]
    public async Task ToDefraUNVTDDOCOMProfileSummary_Maps_All_Properties()
    {
        // Arrange
        var created = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updated = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc);

        var source = new FindDocomCertificateResultType
        {
            offset = 10,
            pageSize = 2,
            DocomCertificateResult =
            [
                new DocomCertificateQueryResultType
                {
                    ID = "DOCOM.GB.2026.0000123",
                    CreateDateTime = created,
                    UpdateDateTime = updated,
                    CountryOfOrigin = [new IDType() { Value = "GB" }],
                    CountryOfDestination = new IDType() { Value = "XI" },
                },
            ],
        };

        // Act
        var result = DocomMapper.Map(source);

        // Assert
        result.Should().NotBeNull();
        await Verify(result);
    }

    [Fact]
    public void ToDefraUNVTDDOCOMProfileSummary_NullResults_ReturnsEmptyItems()
    {
        var source = new FindDocomCertificateResultType
        {
            offset = 0,
            pageSize = 10,
            DocomCertificateResult = null,
        };

        var result = DocomMapper.Map(source);

        result.Items.Should().NotBeNull().And.BeEmpty();
        result.HasMore.Should().BeFalse();
    }
}
