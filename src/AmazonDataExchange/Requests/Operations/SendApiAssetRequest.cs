namespace AmazonDataExchange.Requests.Operations;

/// <summary>
/// The inputs of the SendApiAsset operation.
/// </summary>
public sealed record SendApiAssetRequest
{
    /// <summary>
    /// Asset ID value for the API request.
    /// </summary>
    public required string XAmznDataexchangeAssetId { get; init; }

    /// <summary>
    /// Data set ID value for the API request.
    /// </summary>
    public required string XAmznDataexchangeDataSetId { get; init; }

    /// <summary>
    /// Revision ID value for the API request.
    /// </summary>
    public required string XAmznDataexchangeRevisionId { get; init; }

    /// <summary>
    /// HTTP method value for the API request. Alternatively, you can use the appropriate verb in your request.
    /// </summary>
    public string? XAmznDataexchangeHttpMethod { get; init; }

    /// <summary>
    /// URI path value for the API request. Alternatively, you can set the URI path directly by invoking /v1/{pathValue}.
    /// </summary>
    public string? XAmznDataexchangePath { get; init; }

    public string? Body { get; init; }
}
