using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ImportAssetFromSignedUrlJobErrorDetails
{
    /// <summary>
    /// Details about the job error.
    /// </summary>
    [JsonPropertyName("AssetName")]
    public required string AssetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
