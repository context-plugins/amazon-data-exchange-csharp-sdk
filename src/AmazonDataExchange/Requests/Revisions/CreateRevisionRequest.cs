using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Revisions;

/// <summary>
/// The inputs of the CreateRevision operation.
/// </summary>
public sealed record CreateRevisionRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    public V1DataSetsRevisionsRequest? Body { get; init; }
}
