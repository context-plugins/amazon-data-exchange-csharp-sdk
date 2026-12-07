namespace AmazonDataExchange.Requests.Revisions;

/// <summary>
/// The inputs of the DeleteRevision operation.
/// </summary>
public sealed record DeleteRevisionRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public required string RevisionId { get; init; }
}
