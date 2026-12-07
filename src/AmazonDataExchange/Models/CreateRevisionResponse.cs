using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record CreateRevisionResponse
{
    /// <summary>
    /// The ARN for the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// An optional comment about the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comment")]
    public string? Comment { get; init; }

    /// <summary>
    /// The date and time that the revision was created, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The unique identifier for the data set associated with the data set revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSetId")]
    public string? DataSetId { get; init; }

    /// <summary>
    /// To publish a revision to a data set in a product, the revision must first be finalized. Finalizing a revision tells AWS Data Exchange that your changes to the assets in the revision are complete. After it's in this read-only state, you can publish the revision to your products. Finalized revisions can be published through the AWS Data Exchange console or the AWS Marketplace Catalog API, using the StartChangeSet AWS Marketplace Catalog API action. When using the API, revisions are uniquely identified by their ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Finalized")]
    public bool? Finalized { get; init; }

    /// <summary>
    /// The unique identifier for the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The revision ID of the owned revision corresponding to the entitled revision being viewed. This parameter is returned when a revision owner is viewing the entitled copy of its owned revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceId")]
    public string? SourceId { get; init; }

    /// <summary>
    /// The tags for the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The date and time that the revision was last updated, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// A required comment to inform subscribers of the reason their access to the revision was revoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevocationComment")]
    public string? RevocationComment { get; init; }

    /// <summary>
    /// A status indicating that subscribers' access to the revision was revoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Revoked")]
    public bool? Revoked { get; init; }

    /// <summary>
    /// The date and time that the revision was revoked, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevokedAt")]
    public DateTimeOffset? RevokedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateRevisionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Comment.ValueEquals(other.Comment)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && DataSetId.ValueEquals(other.DataSetId)
            && Finalized.ValueEquals(other.Finalized)
            && Id.ValueEquals(other.Id)
            && SourceId.ValueEquals(other.SourceId)
            && Tags.ValueEquals(other.Tags)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && RevocationComment.ValueEquals(other.RevocationComment)
            && Revoked.ValueEquals(other.Revoked)
            && RevokedAt.ValueEquals(other.RevokedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Comment);
        hash.AddValue(CreatedAt);
        hash.AddValue(DataSetId);
        hash.AddValue(Finalized);
        hash.AddValue(Id);
        hash.AddValue(SourceId);
        hash.AddValue(Tags);
        hash.AddValue(UpdatedAt);
        hash.AddValue(RevocationComment);
        hash.AddValue(Revoked);
        hash.AddValue(RevokedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
