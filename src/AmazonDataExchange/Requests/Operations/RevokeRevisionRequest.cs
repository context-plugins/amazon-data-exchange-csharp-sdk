using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the RevokeRevision operation.
/// </summary>
public sealed record RevokeRevisionRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public required string RevisionId { get; init; }

    public V1DataSetsRevisionsRevokeRequest? Body { get; init; }
}
