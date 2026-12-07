using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record CreateS3DataAccessFromS3BucketRequestDetails
{
    [JsonPropertyName("AssetSource")]
    public required S3DataAccessAssetSourceEntry AssetSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the data set associated with the creation of this Amazon S3 data access.
    /// </summary>
    [JsonPropertyName("DataSetId")]
    public required string DataSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    [JsonPropertyName("RevisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
