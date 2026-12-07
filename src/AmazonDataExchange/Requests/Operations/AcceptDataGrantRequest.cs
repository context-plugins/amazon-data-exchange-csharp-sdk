namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the AcceptDataGrant operation.
/// </summary>
public sealed record AcceptDataGrantRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the data grant to accept.
    /// </summary>
    public required string DataGrantArn { get; init; }
}
