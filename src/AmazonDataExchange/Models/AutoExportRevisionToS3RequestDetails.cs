using System;
using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record AutoExportRevisionToS3RequestDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public ExportServerSideEncryption? Encryption { get; init; }

    [JsonPropertyName("RevisionDestination")]
    public required AutoExportRevisionDestinationEntry RevisionDestination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
