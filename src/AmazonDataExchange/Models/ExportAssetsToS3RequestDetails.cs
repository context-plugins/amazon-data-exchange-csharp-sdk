using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ExportAssetsToS3RequestDetails
{
    /// <summary>
    /// The destination for the asset.
    /// </summary>
    [JsonPropertyName("AssetDestinations")]
    public required IReadOnlyList<AssetDestinationEntry> AssetDestinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the data set associated with this export job.
    /// </summary>
    [JsonPropertyName("DataSetId")]
    public required string DataSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public ExportServerSideEncryption? Encryption { get; init; }

    /// <summary>
    /// The unique identifier for the revision associated with this export request.
    /// </summary>
    [JsonPropertyName("RevisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportAssetsToS3RequestDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetDestinations.ValueEquals(other.AssetDestinations)
            && DataSetId.ValueEquals(other.DataSetId)
            && Encryption.ValueEquals(other.Encryption)
            && RevisionId.ValueEquals(other.RevisionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetDestinations);
        hash.AddValue(DataSetId);
        hash.AddValue(Encryption);
        hash.AddValue(RevisionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
