using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record Details
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetFromSignedUrlJobErrorDetails")]
    public ImportAssetFromSignedUrlJobErrorDetails? ImportAssetFromSignedUrlJobErrorDetails { get; init; }

    /// <summary>
    /// Details about the job error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromS3JobErrorDetails")]
    public IReadOnlyList<AssetSourceEntry>? ImportAssetsFromS3JobErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Details? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImportAssetFromSignedUrlJobErrorDetails.ValueEquals(other.ImportAssetFromSignedUrlJobErrorDetails)
            && ImportAssetsFromS3JobErrorDetails.ValueEquals(other.ImportAssetsFromS3JobErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImportAssetFromSignedUrlJobErrorDetails);
        hash.AddValue(ImportAssetsFromS3JobErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
