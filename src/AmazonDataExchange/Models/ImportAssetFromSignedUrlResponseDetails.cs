using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ImportAssetFromSignedUrlResponseDetails
{
    /// <summary>
    /// The name for the asset associated with this import job.
    /// </summary>
    [JsonPropertyName("AssetName")]
    public required string AssetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the data set associated with this import job.
    /// </summary>
    [JsonPropertyName("DataSetId")]
    public required string DataSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Base64-encoded Md5 hash for the asset, used to ensure the integrity of the file at that location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Md5Hash")]
    public string? Md5Hash { get; init; }

    /// <summary>
    /// The unique identifier for the revision associated with this import response.
    /// </summary>
    [JsonPropertyName("RevisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The signed URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignedUrl")]
    public string? SignedUrl { get; init; }

    /// <summary>
    /// The time and date at which the signed URL expires, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignedUrlExpiresAt")]
    public DateTimeOffset? SignedUrlExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
