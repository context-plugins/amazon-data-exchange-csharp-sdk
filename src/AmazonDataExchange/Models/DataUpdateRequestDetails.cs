using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record DataUpdateRequestDetails
{
    /// <summary>
    /// A datetime in the past when the data was updated. This typically means that the underlying resource supporting the data set was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataUpdatedAt")]
    public DateTimeOffset? DataUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
