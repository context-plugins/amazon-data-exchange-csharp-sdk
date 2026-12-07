using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record ResponseDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportAssetToSignedUrl")]
    public ExportAssetToSignedUrlResponseDetails? ExportAssetToSignedUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportAssetsToS3")]
    public ExportAssetsToS3ResponseDetails? ExportAssetsToS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportRevisionsToS3")]
    public ExportRevisionsToS3ResponseDetails? ExportRevisionsToS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetFromSignedUrl")]
    public ImportAssetFromSignedUrlResponseDetails? ImportAssetFromSignedUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromS3")]
    public ImportAssetsFromS3ResponseDetails? ImportAssetsFromS3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromRedshiftDataShares")]
    public ImportAssetsFromRedshiftDataSharesResponseDetails? ImportAssetsFromRedshiftDataShares { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetFromApiGatewayApi")]
    public ImportAssetFromApiGatewayApiResponseDetails? ImportAssetFromApiGatewayApi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateS3DataAccessFromS3Bucket")]
    public CreateS3DataAccessFromS3BucketResponseDetails? CreateS3DataAccessFromS3Bucket { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportAssetsFromLakeFormationTagPolicy")]
    public ImportAssetsFromLakeFormationTagPolicyResponseDetails? ImportAssetsFromLakeFormationTagPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
