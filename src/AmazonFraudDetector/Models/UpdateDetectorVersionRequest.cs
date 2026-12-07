using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record UpdateDetectorVersionRequest
{
    /// <summary>
    /// The parent detector ID for the detector version you want to update.
    /// </summary>
    [JsonPropertyName("detectorId")]
    public required string DetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detector version ID.
    /// </summary>
    [JsonPropertyName("detectorVersionId")]
    public required string DetectorVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon SageMaker model endpoints to include in the detector version.
    /// </summary>
    [JsonPropertyName("externalModelEndpoints")]
    public required IReadOnlyList<string> ExternalModelEndpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The detector version description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The model versions to include in the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersions")]
    public IReadOnlyList<ModelVersion>? ModelVersions { get; init; }

    /// <summary>
    /// The rule execution mode to add to the detector. If you specify FIRST_MATCHED, Amazon Fraud Detector evaluates rules sequentially, first to last, stopping at the first matched rule. Amazon Fraud dectector then provides the outcomes for that single rule. If you specifiy ALL_MATCHED, Amazon Fraud Detector evaluates all rules and returns the outcomes for all matched rules. You can define and edit the rule mode at the detector version level, when it is in draft status. The default behavior is FIRST_MATCHED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleExecutionMode")]
    public RuleExecutionModeUpdateDetectorVersionRequest? RuleExecutionMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDetectorVersionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && DetectorVersionId.ValueEquals(other.DetectorVersionId)
            && ExternalModelEndpoints.ValueEquals(other.ExternalModelEndpoints)
            && Rules.ValueEquals(other.Rules)
            && Description.ValueEquals(other.Description)
            && ModelVersions.ValueEquals(other.ModelVersions)
            && RuleExecutionMode.ValueEquals(other.RuleExecutionMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(DetectorVersionId);
        hash.AddValue(ExternalModelEndpoints);
        hash.AddValue(Rules);
        hash.AddValue(Description);
        hash.AddValue(ModelVersions);
        hash.AddValue(RuleExecutionMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
