using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record V1DataSetsRevisionsRevokeRequest
{
    /// <summary>
    /// A required comment to inform subscribers of the reason their access to the revision was revoked.
    /// </summary>
    [JsonPropertyName("RevocationComment")]
    public required string RevocationComment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
