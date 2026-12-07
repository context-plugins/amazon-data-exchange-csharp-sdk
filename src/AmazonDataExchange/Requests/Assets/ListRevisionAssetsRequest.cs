namespace AmazonDataExchange.Requests.Assets;

/// <summary>
/// The inputs of the ListRevisionAssets operation.
/// </summary>
public sealed record ListRevisionAssetsRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public required string RevisionId { get; init; }

    /// <summary>
    /// The maximum number of results returned by a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
