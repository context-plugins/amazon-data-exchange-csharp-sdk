using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ListDataSetsResponse
{
    /// <summary>
    /// The data set objects listed by the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSets")]
    public IReadOnlyList<DataSetEntry>? DataSets { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDataSetsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSets.ValueEquals(other.DataSets)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSets);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
