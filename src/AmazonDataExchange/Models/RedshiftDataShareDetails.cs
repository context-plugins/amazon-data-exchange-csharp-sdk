using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record RedshiftDataShareDetails
{
    /// <summary>
    /// The ARN of the underlying Redshift data share that is being affected by this notification.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database name in the Redshift data share that is being affected by this notification.
    /// </summary>
    [JsonPropertyName("Database")]
    public required string Database
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A function name in the Redshift database that is being affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Function")]
    public string? Function { get; init; }

    /// <summary>
    /// A table name in the Redshift database that is being affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Table")]
    public string? Table { get; init; }

    /// <summary>
    /// A schema name in the Redshift database that is being affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schema")]
    public string? Schema { get; init; }

    /// <summary>
    /// A view name in the Redshift database that is being affected by this notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("View")]
    public string? View { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
