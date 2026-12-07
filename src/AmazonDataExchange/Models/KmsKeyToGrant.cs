using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record KmsKeyToGrant
{
    /// <summary>
    /// The AWS KMS CMK (Key Management System Customer Managed Key) used to encrypt S3 objects in the shared S3 Bucket. AWS Data exchange will create a KMS grant for each subscriber to allow them to access and decrypt their entitled data that is encrypted using this KMS key specified.
    /// </summary>
    [JsonPropertyName("KmsKeyArn")]
    public required string KmsKeyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
