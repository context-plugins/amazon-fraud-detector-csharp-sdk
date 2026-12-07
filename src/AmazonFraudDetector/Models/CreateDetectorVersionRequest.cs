using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record CreateDetectorVersionRequest
{
    /// <summary>
    /// The ID of the detector under which you want to create a new version.
    /// </summary>
    [JsonPropertyName("detectorId")]
    public required string DetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Sagemaker model endpoints to include in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModelEndpoints")]
    public IReadOnlyList<string>? ExternalModelEndpoints { get; init; }

    /// <summary>
    /// The rules to include in the detector version.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<Rule> Rules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model versions to include in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersions")]
    public IReadOnlyList<ModelVersion>? ModelVersions { get; init; }

    /// <summary>
    /// The rule execution mode for the rules included in the detector version. You can define and edit the rule mode at the detector version level, when it is in draft status. If you specify FIRST_MATCHED, Amazon Fraud Detector evaluates rules sequentially, first to last, stopping at the first matched rule. Amazon Fraud dectector then provides the outcomes for that single rule. If you specifiy ALL_MATCHED, Amazon Fraud Detector evaluates all rules and returns the outcomes for all matched rules. The default behavior is FIRST_MATCHED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleExecutionMode")]
    public RuleExecutionMode? RuleExecutionMode { get; init; }

    /// <summary>
    /// A collection of key and value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDetectorVersionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && Description.ValueEquals(other.Description)
            && ExternalModelEndpoints.ValueEquals(other.ExternalModelEndpoints)
            && Rules.ValueEquals(other.Rules)
            && ModelVersions.ValueEquals(other.ModelVersions)
            && RuleExecutionMode.ValueEquals(other.RuleExecutionMode)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(Description);
        hash.AddValue(ExternalModelEndpoints);
        hash.AddValue(Rules);
        hash.AddValue(ModelVersions);
        hash.AddValue(RuleExecutionMode);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
