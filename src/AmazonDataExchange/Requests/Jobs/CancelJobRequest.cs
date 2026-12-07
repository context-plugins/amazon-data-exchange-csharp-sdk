namespace AmazonDataExchange.Requests.Jobs;

/// <summary>
/// The inputs of the CancelJob operation.
/// </summary>
public sealed record CancelJobRequest
{
    /// <summary>
    /// The unique identifier for a job.
    /// </summary>
    public required string JobId { get; init; }
}
