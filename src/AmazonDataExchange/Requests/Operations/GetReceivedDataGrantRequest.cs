namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the GetReceivedDataGrant operation.
/// </summary>
public sealed record GetReceivedDataGrantRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the data grant.
    /// </summary>
    public required string DataGrantArn { get; init; }
}
