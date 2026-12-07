using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record S3SnapshotAsset
{
    /// <summary>
    /// The size of the Amazon S3 object that is the object.
    /// </summary>
    [JsonPropertyName("Size")]
    public required double Size { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
