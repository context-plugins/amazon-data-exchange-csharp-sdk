using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record V1DataGrantsRequest
{
    /// <summary>
    /// The name of the data grant.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The distribution scope of the data grant.
    /// </summary>
    [JsonPropertyName("GrantDistributionScope")]
    public required string GrantDistributionScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the data grant receiver.
    /// </summary>
    [JsonPropertyName("ReceiverPrincipal")]
    public required string ReceiverPrincipal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the data set used to create the data grant.
    /// </summary>
    [JsonPropertyName("SourceDataSetId")]
    public required string SourceDataSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when access to the associated data set ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndsAt")]
    public DateTimeOffset? EndsAt { get; init; }

    /// <summary>
    /// The description of the data grant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags to add to the data grant. A tag is a key-value pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1DataGrantsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && GrantDistributionScope.ValueEquals(other.GrantDistributionScope)
            && ReceiverPrincipal.ValueEquals(other.ReceiverPrincipal)
            && SourceDataSetId.ValueEquals(other.SourceDataSetId)
            && EndsAt.ValueEquals(other.EndsAt)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(GrantDistributionScope);
        hash.AddValue(ReceiverPrincipal);
        hash.AddValue(SourceDataSetId);
        hash.AddValue(EndsAt);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
