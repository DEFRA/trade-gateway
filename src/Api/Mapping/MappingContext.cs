namespace Api.Mapping;

/// <param name="LanguageCode">Language used to pick between translated text values.</param>
/// <param name="AttachmentUri">
/// Builds this gateway's link for a TRACES attachment from its document id. Only certificate types
/// whose attachments the gateway serves (CHEDs) set it; without it an attachment carries its
/// document id and filename but no uri.
/// </param>
internal record MappingContext(string LanguageCode, Func<string, string>? AttachmentUri = null);
