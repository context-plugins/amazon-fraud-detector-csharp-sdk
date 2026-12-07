using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record AtiTrainingMetricsValue
{
    /// <summary>
    /// The model's performance metrics data points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricDataPoints")]
    public IReadOnlyList<AtiMetricDataPoint>? MetricDataPoints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelPerformance")]
    public AtiModelPerformance? ModelPerformance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AtiTrainingMetricsValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricDataPoints.ValueEquals(other.MetricDataPoints)
            && ModelPerformance.ValueEquals(other.ModelPerformance)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricDataPoints);
        hash.AddValue(ModelPerformance);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
