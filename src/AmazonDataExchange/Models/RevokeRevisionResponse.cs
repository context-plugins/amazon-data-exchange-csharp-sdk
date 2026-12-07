using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record RevokeRevisionResponse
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
    /// To publish a revision to a data set in a product, the revision must first be finalized. Finalizing a revision tells AWS Data Exchange that changes to the assets in the revision are complete. After it's in this read-only state, you can publish the revision to your products. Finalized revisions can be published through the AWS Data Exchange console or the AWS Marketplace Catalog API, using the StartChangeSet AWS Marketplace Catalog API action. When using the API, revisions are uniquely identified by their ARN.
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
}
