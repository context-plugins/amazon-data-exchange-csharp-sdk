using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the SendDataSetNotification operation.
/// </summary>
public sealed record SendDataSetNotificationRequest
{
    /// <summary>
    /// Affected data set of the notification.
    /// </summary>
    public required string DataSetId { get; init; }

    public V1DataSetsNotificationRequest? Body { get; init; }
}
