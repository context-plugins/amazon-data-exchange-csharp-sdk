using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record LfTag
{
    /// <summary>
    /// The key name for the LF-tag.
    /// </summary>
    [JsonPropertyName("TagKey")]
    public required string TagKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of LF-tag values.
    /// </summary>
    [JsonPropertyName("TagValues")]
    public required IReadOnlyList<string> TagValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LfTag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagKey.ValueEquals(other.TagKey)
            && TagValues.ValueEquals(other.TagValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagKey);
        hash.AddValue(TagValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
