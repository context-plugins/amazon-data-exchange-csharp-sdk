namespace AmazonDataExchange.Requests.Revisions;

/// <summary>
/// The inputs of the ListDataSetRevisions operation.
/// </summary>
public sealed record ListDataSetRevisionsRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The maximum number of results returned by a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
