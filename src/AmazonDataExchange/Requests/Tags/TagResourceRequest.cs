using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies an AWS resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
