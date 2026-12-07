namespace AmazonDataExchange.Requests.Datasets;

/// <summary>
/// The inputs of the ListDataSets operation.
/// </summary>
public sealed record ListDataSetsRequest
{
    /// <summary>
    /// The maximum number of results returned by a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// A property that defines the data set as OWNED by the account (for providers) or ENTITLED to the account (for subscribers).
    /// </summary>
    public string? Origin { get; init; }
}
