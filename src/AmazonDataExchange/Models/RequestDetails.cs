using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record RequestDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportAssetToSignedUrl")]
    public ExportAssetToSignedUrlRequestDetails? ExportAssetToSignedUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportAssetsToS3")]
    public ExportAssetsToS3RequestDetails? ExportAssetsToS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportRevisionsToS3")]
    public ExportRevisionsToS3RequestDetails? ExportRevisionsToS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetFromSignedUrl")]
    public ImportAssetFromSignedUrlRequestDetails? ImportAssetFromSignedUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromS3")]
    public ImportAssetsFromS3RequestDetails? ImportAssetsFromS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromRedshiftDataShares")]
    public ImportAssetsFromRedshiftDataSharesRequestDetails? ImportAssetsFromRedshiftDataShares { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetFromApiGatewayApi")]
    public ImportAssetFromApiGatewayApiRequestDetails? ImportAssetFromApiGatewayApi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateS3DataAccessFromS3Bucket")]
    public CreateS3DataAccessFromS3BucketRequestDetails? CreateS3DataAccessFromS3Bucket { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromLakeFormationTagPolicy")]
    public ImportAssetsFromLakeFormationTagPolicyRequestDetails? ImportAssetsFromLakeFormationTagPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
