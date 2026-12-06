namespace AmazonAuditManager.Requests.Operations;

/// <summary>
/// The inputs of the GetEvidenceFileUploadUrl operation.
/// </summary>
public sealed record GetEvidenceFileUploadUrlRequest
{
    /// <summary>
    /// The file that you want to upload. For a list of supported file formats, see Supported file types for manual evidence in the Audit Manager User Guide.
    /// </summary>
    public required string FileName { get; init; }
}
