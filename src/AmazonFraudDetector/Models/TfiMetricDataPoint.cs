using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record TfiMetricDataPoint
{
    /// <summary>
    /// The false positive rate. This is the percentage of total legitimate events that are incorrectly predicted as fraud.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fpr")]
    public double? Fpr { get; init; }

    /// <summary>
    /// The percentage of fraud events correctly predicted as fraudulent as compared to all events predicted as fraudulent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precision")]
    public double? Precision { get; init; }

    /// <summary>
    /// The true positive rate. This is the percentage of total fraud the model detects. Also known as capture rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tpr")]
    public double? Tpr { get; init; }

    /// <summary>
    /// The model threshold that specifies an acceptable fraud capture rate. For example, a threshold of 500 means any model score 500 or above is labeled as fraud.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("threshold")]
    public double? Threshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
