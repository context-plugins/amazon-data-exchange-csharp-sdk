using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record LakeFormationDataPermissionAsset
{
    [JsonPropertyName("LakeFormationDataPermissionDetails")]
    public required LakeFormationDataPermissionDetails LakeFormationDataPermissionDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data permission type.
    /// </summary>
    [JsonPropertyName("LakeFormationDataPermissionType")]
    public required string LakeFormationDataPermissionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permissions granted to the subscribers on the resource.
    /// </summary>
    [JsonPropertyName("Permissions")]
    public required IReadOnlyList<string> Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM role's ARN that allows AWS Data Exchange to assume the role and grant and revoke permissions to AWS Lake Formation data permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LakeFormationDataPermissionAsset? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LakeFormationDataPermissionDetails.ValueEquals(other.LakeFormationDataPermissionDetails)
            && LakeFormationDataPermissionType.ValueEquals(other.LakeFormationDataPermissionType)
            && Permissions.ValueEquals(other.Permissions)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LakeFormationDataPermissionDetails);
        hash.AddValue(LakeFormationDataPermissionType);
        hash.AddValue(Permissions);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
