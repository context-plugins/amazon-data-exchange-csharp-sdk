using System.Collections.Generic;

namespace AmazonDataExchange.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies an AWS resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The key tags.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
