using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record UncertaintyRange
{
    /// <summary>
    /// The lower bound value of the area under curve (auc).
    /// </summary>
    [JsonPropertyName("lowerBoundValue")]
    public required double LowerBoundValue { get; init; }

    /// <summary>
    /// The upper bound value of the area under curve (auc).
    /// </summary>
    [JsonPropertyName("upperBoundValue")]
    public required double UpperBoundValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
