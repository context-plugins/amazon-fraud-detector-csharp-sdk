using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record PredictionExplanations
{
    /// <summary>
    /// The details of the event variable's impact on the prediction score.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variableImpactExplanations")]
    public IReadOnlyList<VariableImpactExplanation>? VariableImpactExplanations { get; init; }

    /// <summary>
    /// The details of the aggregated variables impact on the prediction score. Account Takeover Insights (ATI) model uses event variables from the login data you provide to continuously calculate a set of variables (aggregated variables) based on historical events. For example, your ATI model might calculate the number of times an user has logged in using the same IP address. In this case, event variables used to derive the aggregated variables are IP address and user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregatedVariablesImpactExplanations")]
    public IReadOnlyList<AggregatedVariablesImpactExplanation>? AggregatedVariablesImpactExplanations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredictionExplanations? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VariableImpactExplanations.ValueEquals(other.VariableImpactExplanations)
            && AggregatedVariablesImpactExplanations.ValueEquals(other.AggregatedVariablesImpactExplanations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VariableImpactExplanations);
        hash.AddValue(AggregatedVariablesImpactExplanations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
