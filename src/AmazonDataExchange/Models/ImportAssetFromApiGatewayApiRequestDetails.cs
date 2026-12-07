using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ImportAssetFromApiGatewayApiRequestDetails
{
    /// <summary>
    /// The API description. Markdown supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDescription")]
    public string? ApiDescription { get; init; }

    /// <summary>
    /// The API Gateway API ID.
    /// </summary>
    [JsonPropertyName("ApiId")]
    public required string ApiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API Gateway API key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiKey")]
    public string? ApiKey { get; init; }

    /// <summary>
    /// The API name.
    /// </summary>
    [JsonPropertyName("ApiName")]
    public required string ApiName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Base64-encoded MD5 hash of the OpenAPI 3.0 JSON API specification file. It is used to ensure the integrity of the file.
    /// </summary>
    [JsonPropertyName("ApiSpecificationMd5Hash")]
    public required string ApiSpecificationMd5Hash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data set ID.
    /// </summary>
    [JsonPropertyName("DataSetId")]
    public required string DataSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol type.
    /// </summary>
    [JsonPropertyName("ProtocolType")]
    public required string ProtocolType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision ID.
    /// </summary>
    [JsonPropertyName("RevisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API stage.
    /// </summary>
    [JsonPropertyName("Stage")]
    public required string Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
