using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Revisions;

/// <summary>
/// The inputs of the UpdateRevision operation.
/// </summary>
public sealed record UpdateRevisionRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public required string RevisionId { get; init; }

    public V1DataSetsRevisionsRequestUpdateRevision? Body { get; init; }
}
