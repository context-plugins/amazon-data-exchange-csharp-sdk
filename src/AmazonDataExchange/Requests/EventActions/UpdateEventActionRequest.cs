using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.EventActions;

/// <summary>
/// The inputs of the UpdateEventAction operation.
/// </summary>
public sealed record UpdateEventActionRequest
{
    /// <summary>
    /// The unique identifier for the event action.
    /// </summary>
    public required string EventActionId { get; init; }

    public V1EventActionsRequestUpdateEventAction? Body { get; init; }
}
