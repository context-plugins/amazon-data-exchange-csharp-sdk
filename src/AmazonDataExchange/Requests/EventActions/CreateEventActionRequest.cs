using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.EventActions;

/// <summary>
/// The inputs of the CreateEventAction operation.
/// </summary>
public sealed record CreateEventActionRequest
{
    public V1EventActionsRequest? Body { get; init; }
}
