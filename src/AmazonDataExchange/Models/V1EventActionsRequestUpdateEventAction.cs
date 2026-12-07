using System.Text.Json.Serialization;
using AmazonDataExchange.Core.Models;

namespace AmazonDataExchange.Models;

public record V1EventActionsRequestUpdateEventAction
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionModel? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
