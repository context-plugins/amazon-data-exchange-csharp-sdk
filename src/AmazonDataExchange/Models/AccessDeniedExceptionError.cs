using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record AccessDeniedExceptionError
{
    /// <summary>
    /// Access to the resource is denied.
    /// </summary>
    [JsonPropertyName("Message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
