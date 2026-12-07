namespace AmazonDataExchange.Requests.Datasets;

/// <summary>
/// The inputs of the GetDataSet operation.
/// </summary>
public sealed record GetDataSetRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }
}
