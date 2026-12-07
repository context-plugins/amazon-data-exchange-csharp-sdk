using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ExportRevisionsToS3RequestDetails
{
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
    /// The destination for the revision.
    /// </summary>
    [JsonPropertyName("RevisionDestinations")]
    public required IReadOnlyList<RevisionDestinationEntry> RevisionDestinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportRevisionsToS3RequestDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSetId.ValueEquals(other.DataSetId)
            && Encryption.ValueEquals(other.Encryption)
            && RevisionDestinations.ValueEquals(other.RevisionDestinations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSetId);
        hash.AddValue(Encryption);
        hash.AddValue(RevisionDestinations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
