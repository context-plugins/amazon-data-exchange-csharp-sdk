using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ApiGatewayApiAsset
{
    /// <summary>
    /// The API description of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDescription")]
    public string? ApiDescription { get; init; }

    /// <summary>
    /// The API endpoint of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiEndpoint")]
    public string? ApiEndpoint { get; init; }

    /// <summary>
    /// The unique identifier of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiId")]
    public string? ApiId { get; init; }

    /// <summary>
    /// The API key of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiKey")]
    public string? ApiKey { get; init; }

    /// <summary>
    /// The API name of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiName")]
    public string? ApiName { get; init; }

    /// <summary>
    /// The download URL of the API specification of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiSpecificationDownloadUrl")]
    public string? ApiSpecificationDownloadUrl { get; init; }

    /// <summary>
    /// The date and time that the upload URL expires, in ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiSpecificationDownloadUrlExpiresAt")]
    public DateTimeOffset? ApiSpecificationDownloadUrlExpiresAt { get; init; }

    /// <summary>
    /// The protocol type of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProtocolType")]
    public string? ProtocolType { get; init; }

    /// <summary>
    /// The stage of the API asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stage")]
    public string? Stage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
