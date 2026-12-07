using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record SchemaChangeRequestDetails
{
    /// <summary>
    /// List of schema changes happening in the scope of this notification. This can have up to 100 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Changes")]
    public IReadOnlyList<SchemaChangeDetails>? Changes { get; init; }

    /// <summary>
    /// A date in the future when the schema change is taking effect.
    /// </summary>
    [JsonPropertyName("SchemaChangeAt")]
    public required DateTimeOffset SchemaChangeAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaChangeRequestDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Changes.ValueEquals(other.Changes)
            && SchemaChangeAt.ValueEquals(other.SchemaChangeAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Changes);
        hash.AddValue(SchemaChangeAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
