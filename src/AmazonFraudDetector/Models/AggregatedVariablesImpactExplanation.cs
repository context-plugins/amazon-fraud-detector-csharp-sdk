using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record AggregatedVariablesImpactExplanation
{
    /// <summary>
    /// The names of all the event variables that were used to derive the aggregated variables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventVariableNames")]
    public IReadOnlyList<string>? EventVariableNames { get; init; }

    /// <summary>
    /// The relative impact of the aggregated variables in terms of magnitude on the prediction scores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relativeImpact")]
    public string? RelativeImpact { get; init; }

    /// <summary>
    /// The raw, uninterpreted value represented as log-odds of the fraud. These values are usually between -10 to +10, but range from -infinity to +infinity. A positive value indicates that the variables drove the risk score up. A negative value indicates that the variables drove the risk score down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logOddsImpact")]
    public double? LogOddsImpact { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AggregatedVariablesImpactExplanation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventVariableNames.ValueEquals(other.EventVariableNames)
            && RelativeImpact.ValueEquals(other.RelativeImpact)
            && LogOddsImpact.ValueEquals(other.LogOddsImpact)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventVariableNames);
        hash.AddValue(RelativeImpact);
        hash.AddValue(LogOddsImpact);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
