using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record TableLfTagPolicyAndPermissions
{
    /// <summary>
    /// A list of LF-tag conditions that apply to table resources.
    /// </summary>
    [JsonPropertyName("Expression")]
    public required IReadOnlyList<LfTag> Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permissions granted to subscribers on table resources.
    /// </summary>
    [JsonPropertyName("Permissions")]
    public required IReadOnlyList<string> Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TableLfTagPolicyAndPermissions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expression.ValueEquals(other.Expression)
            && Permissions.ValueEquals(other.Permissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expression);
        hash.AddValue(Permissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
