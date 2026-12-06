using System.Collections.Generic;

namespace AmazonAuditManager.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the specified resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The name or key of the tag.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
