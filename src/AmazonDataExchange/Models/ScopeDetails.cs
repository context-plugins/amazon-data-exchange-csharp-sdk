using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ScopeDetails
{
    /// <summary>
    /// Underlying LF resources that will be affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LakeFormationTagPolicies")]
    public IReadOnlyList<LakeFormationTagPolicyDetails>? LakeFormationTagPolicies { get; init; }

    /// <summary>
    /// Underlying Redshift resources that will be affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDataShares")]
    public IReadOnlyList<RedshiftDataShareDetails>? RedshiftDataShares { get; init; }

    /// <summary>
    /// Underlying S3 resources that will be affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3DataAccesses")]
    public IReadOnlyList<S3DataAccessDetails>? S3DataAccesses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScopeDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LakeFormationTagPolicies.ValueEquals(other.LakeFormationTagPolicies)
            && RedshiftDataShares.ValueEquals(other.RedshiftDataShares)
            && S3DataAccesses.ValueEquals(other.S3DataAccesses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LakeFormationTagPolicies);
        hash.AddValue(RedshiftDataShares);
        hash.AddValue(S3DataAccesses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
