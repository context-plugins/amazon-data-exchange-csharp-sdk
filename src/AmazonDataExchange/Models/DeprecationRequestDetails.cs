using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record DeprecationRequestDetails
{
    /// <summary>
    /// A datetime in the future when the data set will be deprecated.
    /// </summary>
    [JsonPropertyName("DeprecationAt")]
    public required DateTimeOffset DeprecationAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
