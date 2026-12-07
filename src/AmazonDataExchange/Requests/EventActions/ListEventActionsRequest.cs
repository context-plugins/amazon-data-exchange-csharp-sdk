namespace AmazonDataExchange.Requests.EventActions;

/// <summary>
/// The inputs of the ListEventActions operation.
/// </summary>
public sealed record ListEventActionsRequest
{
    /// <summary>
    /// The unique identifier for the event source.
    /// </summary>
    public string? EventSourceId { get; init; }

    /// <summary>
    /// The maximum number of results returned by a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
