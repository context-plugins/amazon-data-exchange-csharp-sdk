namespace AmazonDataExchange.Requests.Jobs;

/// <summary>
/// The inputs of the ListJobs operation.
/// </summary>
public sealed record ListJobsRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public string? DataSetId { get; init; }

    /// <summary>
    /// The maximum number of results returned by a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public string? RevisionId { get; init; }
}
