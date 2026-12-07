using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record AggregatedLogOddsMetric
{
    /// <summary>
    /// The names of all the variables.
    /// </summary>
    [JsonPropertyName("variableNames")]
    public required IReadOnlyList<string> VariableNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relative importance of the variables in the list to the other event variable.
    /// </summary>
    [JsonPropertyName("aggregatedVariablesImportance")]
    public required double AggregatedVariablesImportance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AggregatedLogOddsMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VariableNames.ValueEquals(other.VariableNames)
            && AggregatedVariablesImportance.ValueEquals(other.AggregatedVariablesImportance)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VariableNames);
        hash.AddValue(AggregatedVariablesImportance);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
