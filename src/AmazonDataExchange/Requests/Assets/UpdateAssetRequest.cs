using AmazonDataExchange.Models;

namespace AmazonDataExchange.Requests.Assets;

/// <summary>
/// The inputs of the UpdateAsset operation.
/// </summary>
public sealed record UpdateAssetRequest
{
    /// <summary>
    /// The unique identifier for an asset.
    /// </summary>
    public required string AssetId { get; init; }

    /// <summary>
    /// The unique identifier for a data set.
    /// </summary>
    public required string DataSetId { get; init; }

    /// <summary>
    /// The unique identifier for a revision.
    /// </summary>
    public required string RevisionId { get; init; }

    public V1DataSetsRevisionsAssetsAssetIdRequest? Body { get; init; }
}
