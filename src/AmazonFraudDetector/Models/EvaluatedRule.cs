using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record EvaluatedRule
{
    /// <summary>
    /// The rule ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleId")]
    public string? RuleId { get; init; }

    /// <summary>
    /// The rule version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleVersion")]
    public string? RuleVersion { get; init; }

    /// <summary>
    /// The rule expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public string? Expression { get; init; }

    /// <summary>
    /// The rule expression value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expressionWithValues")]
    public string? ExpressionWithValues { get; init; }

    /// <summary>
    /// The rule outcome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomes")]
    public IReadOnlyList<string>? Outcomes { get; init; }

    /// <summary>
    /// Indicates whether the rule was evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluated")]
    public bool? Evaluated { get; init; }

    /// <summary>
    /// Indicates whether the rule matched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matched")]
    public bool? Matched { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluatedRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && RuleVersion.ValueEquals(other.RuleVersion)
            && Expression.ValueEquals(other.Expression)
            && ExpressionWithValues.ValueEquals(other.ExpressionWithValues)
            && Outcomes.ValueEquals(other.Outcomes)
            && Evaluated.ValueEquals(other.Evaluated)
            && Matched.ValueEquals(other.Matched)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(RuleVersion);
        hash.AddValue(Expression);
        hash.AddValue(ExpressionWithValues);
        hash.AddValue(Outcomes);
        hash.AddValue(Evaluated);
        hash.AddValue(Matched);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
