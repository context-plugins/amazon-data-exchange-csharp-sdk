using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record SendApiAssetResponse
{
    /// <summary>
    /// The response body from the underlying API tracked by the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Body")]
    public string? Body { get; init; }

    /// <summary>
    /// The response headers from the underlying API tracked by the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResponseHeaders")]
    public IReadOnlyDictionary<string, string>? ResponseHeaders
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SendApiAssetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Body.ValueEquals(other.Body)
            && ResponseHeaders.ValueEquals(other.ResponseHeaders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Body);
        hash.AddValue(ResponseHeaders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
