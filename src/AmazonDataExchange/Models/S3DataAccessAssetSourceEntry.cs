using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record S3DataAccessAssetSourceEntry
{
    /// <summary>
    /// The Amazon S3 bucket used for hosting shared data in the Amazon S3 data access.
    /// </summary>
    [JsonPropertyName("Bucket")]
    public required string Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Organizes Amazon S3 asset key prefixes stored in an Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyPrefixes")]
    public IReadOnlyList<string>? KeyPrefixes { get; init; }

    /// <summary>
    /// The keys used to create the Amazon S3 data access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Keys")]
    public IReadOnlyList<string>? Keys { get; init; }

    /// <summary>
    /// List of AWS KMS CMKs (Key Management System Customer Managed Keys) and ARNs used to encrypt S3 objects being shared in this S3 Data Access asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeysToGrant")]
    public IReadOnlyList<KmsKeyToGrant>? KmsKeysToGrant { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3DataAccessAssetSourceEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Bucket.ValueEquals(other.Bucket)
            && KeyPrefixes.ValueEquals(other.KeyPrefixes)
            && Keys.ValueEquals(other.Keys)
            && KmsKeysToGrant.ValueEquals(other.KmsKeysToGrant)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Bucket);
        hash.AddValue(KeyPrefixes);
        hash.AddValue(Keys);
        hash.AddValue(KmsKeysToGrant);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
