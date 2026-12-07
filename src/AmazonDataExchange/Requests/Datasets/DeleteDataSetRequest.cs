namespace AmazonDataExchange.Requests.Datasets;

/// <summary>
/// The inputs of the DeleteDataSet operation.
/// </summary>
public sealed record DeleteDataSetRequest
{
    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }
}
