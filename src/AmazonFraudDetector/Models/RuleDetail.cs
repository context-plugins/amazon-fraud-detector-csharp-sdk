using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record RuleDetail
{
    /// <summary>
    /// The rule ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleId")]
    public string? RuleId { get; init; }

    /// <summary>
    /// The rule description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The detector for which the rule is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorId")]
    public string? DetectorId { get; init; }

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
    /// The rule language.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public Language? Language { get; init; }

    /// <summary>
    /// The rule outcomes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomes")]
    public IReadOnlyList<string>? Outcomes { get; init; }

    /// <summary>
    /// Timestamp of the last time the rule was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// The timestamp of when the rule was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTime")]
    public string? CreatedTime { get; init; }

    /// <summary>
    /// The rule ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && Description.ValueEquals(other.Description)
            && DetectorId.ValueEquals(other.DetectorId)
            && RuleVersion.ValueEquals(other.RuleVersion)
            && Expression.ValueEquals(other.Expression)
            && Language.ValueEquals(other.Language)
            && Outcomes.ValueEquals(other.Outcomes)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(Description);
        hash.AddValue(DetectorId);
        hash.AddValue(RuleVersion);
        hash.AddValue(Expression);
        hash.AddValue(Language);
        hash.AddValue(Outcomes);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(CreatedTime);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
