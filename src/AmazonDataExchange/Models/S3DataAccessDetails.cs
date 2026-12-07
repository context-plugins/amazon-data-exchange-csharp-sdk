using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record S3DataAccessDetails
{
    /// <summary>
    /// A list of the key prefixes affected by this notification. This can have up to 50 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyPrefixes")]
    public IReadOnlyList<string>? KeyPrefixes { get; init; }

    /// <summary>
    /// A list of the keys affected by this notification. This can have up to 50 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Keys")]
    public IReadOnlyList<string>? Keys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3DataAccessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyPrefixes.ValueEquals(other.KeyPrefixes)
            && Keys.ValueEquals(other.Keys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyPrefixes);
        hash.AddValue(Keys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
