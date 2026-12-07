using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record AssetDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3SnapshotAsset")]
    public S3SnapshotAsset? S3SnapshotAsset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftDataShareAsset")]
    public RedshiftDataShareAsset? RedshiftDataShareAsset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiGatewayApiAsset")]
    public ApiGatewayApiAsset? ApiGatewayApiAsset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3DataAccessAsset")]
    public S3DataAccessAsset? S3DataAccessAsset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LakeFormationDataPermissionAsset")]
    public LakeFormationDataPermissionAsset? LakeFormationDataPermissionAsset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
