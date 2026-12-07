using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record GetDetectorVersionResult
{
    /// <summary>
    /// The detector ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorId")]
    public string? DetectorId { get; init; }

    /// <summary>
    /// The detector version ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersionId")]
    public string? DetectorVersionId { get; init; }

    /// <summary>
    /// The detector version description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon SageMaker model endpoints included in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModelEndpoints")]
    public IReadOnlyList<string>? ExternalModelEndpoints { get; init; }

    /// <summary>
    /// The model versions included in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersions")]
    public IReadOnlyList<ModelVersion>? ModelVersions { get; init; }

    /// <summary>
    /// The rules included in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<Rule>? Rules { get; init; }

    /// <summary>
    /// The status of the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonFraudDetectorDetectorVersionApi? Status { get; init; }

    /// <summary>
    /// The timestamp when the detector version was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// The timestamp when the detector version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTime")]
    public string? CreatedTime { get; init; }

    /// <summary>
    /// The execution mode of the rule in the dectector FIRST_MATCHED indicates that Amazon Fraud Detector evaluates rules sequentially, first to last, stopping at the first matched rule. Amazon Fraud dectector then provides the outcomes for that single rule. ALL_MATCHED indicates that Amazon Fraud Detector evaluates all rules and returns the outcomes for all matched rules. You can define and edit the rule mode at the detector version level, when it is in draft status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleExecutionMode")]
    public RuleExecutionModeGetDetectorVersionResult? RuleExecutionMode { get; init; }

    /// <summary>
    /// The detector version ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDetectorVersionResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && DetectorVersionId.ValueEquals(other.DetectorVersionId)
            && Description.ValueEquals(other.Description)
            && ExternalModelEndpoints.ValueEquals(other.ExternalModelEndpoints)
            && ModelVersions.ValueEquals(other.ModelVersions)
            && Rules.ValueEquals(other.Rules)
            && Status.ValueEquals(other.Status)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && RuleExecutionMode.ValueEquals(other.RuleExecutionMode)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(DetectorVersionId);
        hash.AddValue(Description);
        hash.AddValue(ExternalModelEndpoints);
        hash.AddValue(ModelVersions);
        hash.AddValue(Rules);
        hash.AddValue(Status);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(CreatedTime);
        hash.AddValue(RuleExecutionMode);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
