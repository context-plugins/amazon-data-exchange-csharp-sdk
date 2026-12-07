using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Datasets;

/// <summary>
/// The inputs of the CreateDataSet operation.
/// </summary>
public sealed record CreateDataSetRequest
{
    public V1DataSetsRequest? Body { get; init; }
}
