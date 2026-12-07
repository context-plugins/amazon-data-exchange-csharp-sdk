using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Extensions;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record JobEntry
{
    /// <summary>
    /// The ARN for the job.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetConfiguration")]
    public AssetConfiguration? AssetConfiguration { get; init; }

    /// <summary>
    /// The date and time that the job was created, in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("Details")]
    public required ResponseDetails Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Errors for jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public IReadOnlyList<JobError>? Errors { get; init; }

    /// <summary>
    /// The unique identifier for the job.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the job.
    /// </summary>
    [JsonPropertyName("State")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job type.
    /// </summary>
    [JsonPropertyName("Type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the job was last updated, in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && AssetConfiguration.ValueEquals(other.AssetConfiguration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Details.ValueEquals(other.Details)
            && Errors.ValueEquals(other.Errors)
            && Id.ValueEquals(other.Id)
            && State.ValueEquals(other.State)
            && Type.ValueEquals(other.Type)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(AssetConfiguration);
        hash.AddValue(CreatedAt);
        hash.AddValue(Details);
        hash.AddValue(Errors);
        hash.AddValue(Id);
        hash.AddValue(State);
        hash.AddValue(Type);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
