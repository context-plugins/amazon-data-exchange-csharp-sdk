namespace AmazonDataExchange.Requests.Jobs;

/// <summary>
/// The inputs of the GetJob operation.
/// </summary>
public sealed record GetJobRequest
{
    /// <summary>
    /// The unique identifier for a job.
    /// </summary>
    public required string JobId { get; init; }
}
