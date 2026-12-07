using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record GetEventPredictionResult
{
    /// <summary>
    /// The model scores. Amazon Fraud Detector generates model scores between 0 and 1000, where 0 is low fraud risk and 1000 is high fraud risk. Model scores are directly related to the false positive rate (FPR). For example, a score of 600 corresponds to an estimated 10% false positive rate whereas a score of 900 corresponds to an estimated 2% false positive rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelScores")]
    public IReadOnlyList<ModelScores>? ModelScores { get; init; }

    /// <summary>
    /// The results from the rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleResults")]
    public IReadOnlyList<RuleResult>? RuleResults { get; init; }

    /// <summary>
    /// The model scores for Amazon SageMaker models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModelOutputs")]
    public IReadOnlyList<ExternalModelOutputs>? ExternalModelOutputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventPredictionResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelScores.ValueEquals(other.ModelScores)
            && RuleResults.ValueEquals(other.RuleResults)
            && ExternalModelOutputs.ValueEquals(other.ExternalModelOutputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelScores);
        hash.AddValue(RuleResults);
        hash.AddValue(ExternalModelOutputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
