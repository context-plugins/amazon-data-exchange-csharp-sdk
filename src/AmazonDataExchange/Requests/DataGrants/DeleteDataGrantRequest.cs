namespace AmazonDataExchange.Requests.DataGrants;

/// <summary>
/// The inputs of the DeleteDataGrant operation.
/// </summary>
public sealed record DeleteDataGrantRequest
{
    /// <summary>
    /// The ID of the data grant to delete.
    /// </summary>
    public required string DataGrantId { get; init; }
}
