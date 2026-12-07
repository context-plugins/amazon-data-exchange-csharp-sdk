using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record DataGrantSummaryEntry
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
