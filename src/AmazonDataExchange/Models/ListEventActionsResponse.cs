using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ListEventActionsResponse
{
    /// <summary>
    /// The event action objects listed by the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventActions")]
    public IReadOnlyList<EventActionEntry>? EventActions { get; init; }

    /// <summary>
    /// The token value retrieved from a previous call to access the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEventActionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventActions.ValueEquals(other.EventActions)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventActions);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
