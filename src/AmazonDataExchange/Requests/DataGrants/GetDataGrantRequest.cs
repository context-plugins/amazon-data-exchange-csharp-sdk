namespace AmazonDataExchange.Requests.DataGrants;

/// <summary>
/// The inputs of the GetDataGrant operation.
/// </summary>
public sealed record GetDataGrantRequest
{
    /// <summary>
    /// The ID of the data grant.
    /// </summary>
    public required string DataGrantId { get; init; }
}
