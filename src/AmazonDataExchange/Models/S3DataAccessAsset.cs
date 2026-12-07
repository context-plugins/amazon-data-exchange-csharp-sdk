using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record S3DataAccessAsset
{
    /// <summary>
    /// The Amazon S3 bucket hosting data to be shared in the S3 data access.
    /// </summary>
    [JsonPropertyName("Bucket")]
    public required string Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 bucket used for hosting shared data in the Amazon S3 data access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyPrefixes")]
    public IReadOnlyList<string>? KeyPrefixes { get; init; }

    /// <summary>
    /// S3 keys made available using this asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Keys")]
    public IReadOnlyList<string>? Keys { get; init; }

    /// <summary>
    /// The automatically-generated bucket-style alias for your Amazon S3 Access Point. Customers can access their entitled data using the S3 Access Point alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3AccessPointAlias")]
    public string? S3AccessPointAlias { get; init; }

    /// <summary>
    /// The ARN for your Amazon S3 Access Point. Customers can also access their entitled data using the S3 Access Point ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3AccessPointArn")]
    public string? S3AccessPointArn { get; init; }

    /// <summary>
    /// List of AWS KMS CMKs (Key Management System Customer Managed Keys) and ARNs used to encrypt S3 objects being shared in this S3 Data Access asset. Providers must include all AWS KMS keys used to encrypt these shared S3 objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeysToGrant")]
    public IReadOnlyList<KmsKeyToGrant>? KmsKeysToGrant { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3DataAccessAsset? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Bucket.ValueEquals(other.Bucket)
            && KeyPrefixes.ValueEquals(other.KeyPrefixes)
            && Keys.ValueEquals(other.Keys)
            && S3AccessPointAlias.ValueEquals(other.S3AccessPointAlias)
            && S3AccessPointArn.ValueEquals(other.S3AccessPointArn)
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
        hash.AddValue(S3AccessPointAlias);
        hash.AddValue(S3AccessPointArn);
        hash.AddValue(KmsKeysToGrant);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
