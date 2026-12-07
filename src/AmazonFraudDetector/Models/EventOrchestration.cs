using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record EventOrchestration
{
    /// <summary>
    /// Specifies if event orchestration is enabled through Amazon EventBridge.
    /// </summary>
    [JsonPropertyName("eventBridgeEnabled")]
    public required bool EventBridgeEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
