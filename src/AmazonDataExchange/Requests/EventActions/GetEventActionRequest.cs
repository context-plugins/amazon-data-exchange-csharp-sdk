namespace AmazonDataExchange.Requests.EventActions;

/// <summary>
/// The inputs of the GetEventAction operation.
/// </summary>
public sealed record GetEventActionRequest
{
    /// <summary>
    /// The unique identifier for the event action.
    /// </summary>
    public required string EventActionId { get; init; }
}
