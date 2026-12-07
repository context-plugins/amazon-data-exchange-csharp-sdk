namespace AmazonDataExchange.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies an AWS resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
