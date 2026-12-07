using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record ExternalModelSummary
{
    /// <summary>
    /// The endpoint of the Amazon SageMaker model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelEndpoint")]
    public string? ModelEndpoint { get; init; }

    /// <summary>
    /// The source of the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelSource")]
    public ModelSource? ModelSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
