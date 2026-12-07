using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Jobs;

/// <summary>
/// The inputs of the CreateJob operation.
/// </summary>
public sealed record CreateJobRequest
{
    public V1JobsRequest? Body { get; init; }
}
