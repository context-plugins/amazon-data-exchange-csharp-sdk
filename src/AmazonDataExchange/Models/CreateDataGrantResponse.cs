using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record CreateDataGrantResponse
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
    /// The Amazon Web Services account ID of the data grant sender.
    /// </summary>
    [JsonPropertyName("SenderPrincipal")]
    public required string SenderPrincipal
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
    /// The description of the data grant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The acceptance state of the data grant.
    /// </summary>
    [JsonPropertyName("AcceptanceState")]
    public required string AcceptanceState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the data grant was accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptedAt")]
    public DateTimeOffset? AcceptedAt { get; init; }

    /// <summary>
    /// The timestamp of when access to the associated data set ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndsAt")]
    public DateTimeOffset? EndsAt { get; init; }

    /// <summary>
    /// The distribution scope for the data grant.
    /// </summary>
    [JsonPropertyName("GrantDistributionScope")]
    public required string GrantDistributionScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the data set associated to the data grant.
    /// </summary>
    [JsonPropertyName("DataSetId")]
    public required string DataSetId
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
    /// The ID of the data grant.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the data grant.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the data grant was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the data grant was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The tags associated to the data grant. A tag is a key-value pair.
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

    public virtual bool Equals(CreateDataGrantResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && SenderPrincipal.ValueEquals(other.SenderPrincipal)
            && ReceiverPrincipal.ValueEquals(other.ReceiverPrincipal)
            && Description.ValueEquals(other.Description)
            && AcceptanceState.ValueEquals(other.AcceptanceState)
            && AcceptedAt.ValueEquals(other.AcceptedAt)
            && EndsAt.ValueEquals(other.EndsAt)
            && GrantDistributionScope.ValueEquals(other.GrantDistributionScope)
            && DataSetId.ValueEquals(other.DataSetId)
            && SourceDataSetId.ValueEquals(other.SourceDataSetId)
            && Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(SenderPrincipal);
        hash.AddValue(ReceiverPrincipal);
        hash.AddValue(Description);
        hash.AddValue(AcceptanceState);
        hash.AddValue(AcceptedAt);
        hash.AddValue(EndsAt);
        hash.AddValue(GrantDistributionScope);
        hash.AddValue(DataSetId);
        hash.AddValue(SourceDataSetId);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
