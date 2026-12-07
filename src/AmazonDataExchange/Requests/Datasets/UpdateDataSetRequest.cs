using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Datasets;

/// <summary>
/// The inputs of the UpdateDataSet operation.
/// </summary>
public sealed record UpdateDataSetRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    public V1DataSetsRequestUpdateDataSet? Body { get; init; }
}
