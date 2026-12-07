namespace AmazonDataExchange.Requests.EventActions;

/// <summary>
/// The inputs of the DeleteEventAction operation.
/// </summary>
public sealed record DeleteEventActionRequest
{
    /// <summary>
    /// The unique identifier for the event action.
    /// </summary>
    public required string EventActionId { get; init; }
}
