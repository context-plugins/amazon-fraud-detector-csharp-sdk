using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record TrainingMetricsV2
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ofi")]
    public OfiTrainingMetricsValue? Ofi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tfi")]
    public TfiTrainingMetricsValue? Tfi { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ati")]
    public AtiTrainingMetricsValue? Ati { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
