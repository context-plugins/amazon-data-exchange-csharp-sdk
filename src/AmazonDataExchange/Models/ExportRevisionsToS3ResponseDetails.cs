using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ExportRevisionsToS3ResponseDetails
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
    /// The destination in Amazon S3 where the revision is exported.
    /// </summary>
    [JsonPropertyName("RevisionDestinations")]
    public required IReadOnlyList<RevisionDestinationEntry> RevisionDestinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the event action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventActionArn")]
    public string? EventActionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportRevisionsToS3ResponseDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSetId.ValueEquals(other.DataSetId)
            && Encryption.ValueEquals(other.Encryption)
            && RevisionDestinations.ValueEquals(other.RevisionDestinations)
            && EventActionArn.ValueEquals(other.EventActionArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSetId);
        hash.AddValue(Encryption);
        hash.AddValue(RevisionDestinations);
        hash.AddValue(EventActionArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
