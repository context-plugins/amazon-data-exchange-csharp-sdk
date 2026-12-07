namespace AmazonDataExchange.Requests.Jobs;

/// <summary>
/// The inputs of the StartJob operation.
/// </summary>
public sealed record StartJobRequest
{
    /// <summary>
    /// The unique identifier for a job.
    /// </summary>
    public required string JobId { get; init; }
}
