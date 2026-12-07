using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ImportAssetsFromRedshiftDataSharesResponseDetails
{
    /// <summary>
    /// A list of Amazon Redshift datashare asset sources.
    /// </summary>
    [JsonPropertyName("AssetSources")]
    public required IReadOnlyList<RedshiftDataShareAssetSourceEntry> AssetSources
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
    /// The unique identifier for the revision associated with this import job.
    /// </summary>
    [JsonPropertyName("RevisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportAssetsFromRedshiftDataSharesResponseDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetSources.ValueEquals(other.AssetSources)
            && DataSetId.ValueEquals(other.DataSetId)
            && RevisionId.ValueEquals(other.RevisionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetSources);
        hash.AddValue(DataSetId);
        hash.AddValue(RevisionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
