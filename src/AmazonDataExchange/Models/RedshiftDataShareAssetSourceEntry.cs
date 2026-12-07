using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record RedshiftDataShareAssetSourceEntry
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the datashare asset.
    /// </summary>
    [JsonPropertyName("DataShareArn")]
    public required string DataShareArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
