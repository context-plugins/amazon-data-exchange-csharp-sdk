using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.DataGrants;

/// <summary>
/// The inputs of the CreateDataGrant operation.
/// </summary>
public sealed record CreateDataGrantRequest
{
    public V1DataGrantsRequest? Body { get; init; }
}
