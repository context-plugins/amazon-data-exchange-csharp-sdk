using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ImportAssetFromApiGatewayApiResponseDetails
{
    /// <summary>
    /// The API description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDescription")]
    public string? ApiDescription { get; init; }

    /// <summary>
    /// The API ID.
    /// </summary>
    [JsonPropertyName("ApiId")]
    public required string ApiId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API key.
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
    /// The Base64-encoded Md5 hash for the API asset, used to ensure the integrity of the API at that location.
    /// </summary>
    [JsonPropertyName("ApiSpecificationMd5Hash")]
    public required string ApiSpecificationMd5Hash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The upload URL of the API specification.
    /// </summary>
    [JsonPropertyName("ApiSpecificationUploadUrl")]
    public required string ApiSpecificationUploadUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the upload URL expires, in ISO 8601 format.
    /// </summary>
    [JsonPropertyName("ApiSpecificationUploadUrlExpiresAt")]
    public required DateTimeOffset ApiSpecificationUploadUrlExpiresAt { get; init; }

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
