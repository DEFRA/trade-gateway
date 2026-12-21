#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using System.ComponentModel;
using System.Collections.Generic;

namespace Trade.Gateway.Api.Contract.Certificate;
public partial record AttachmentBinaryObject
{
    [JsonPropertyName("format")]
    public string? Format { get; init; }

    [JsonPropertyName("mimeCode")]
    public string? MimeCode { get; init; }

    [JsonPropertyName("uri")]
    public string? Uri { get; init; }

    [JsonPropertyName("documentId")]
    [Description("Source system's identifier for the attached file (TRACES `uri:documentid:{documentId}`). Absent for attachments that are plain links.")]
    public string? DocumentId { get; init; }

    [JsonPropertyName("filename")]
    [Description("Original filename for the attachment, where the by-reference pattern carries metadata alongside the URI.")]
    public string? Filename { get; init; }
}
