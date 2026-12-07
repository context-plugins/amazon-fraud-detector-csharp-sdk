using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record GetEventPredictionMetadataResult
{
    /// <summary>
    /// The event ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventId")]
    public string? EventId { get; init; }

    /// <summary>
    /// The event type associated with the detector specified for this prediction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeName")]
    public string? EventTypeName { get; init; }

    /// <summary>
    /// The entity ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The entity type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityType")]
    public string? EntityType { get; init; }

    /// <summary>
    /// The timestamp for when the prediction was generated for the associated event ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTimestamp")]
    public string? EventTimestamp { get; init; }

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
    /// The status of the detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersionStatus")]
    public string? DetectorVersionStatus { get; init; }

    /// <summary>
    /// A list of event variables that influenced the prediction scores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventVariables")]
    public IReadOnlyList<EventVariableSummary>? EventVariables { get; init; }

    /// <summary>
    /// List of rules associated with the detector version that were used for evaluating variable values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<EvaluatedRule>? Rules { get; init; }

    /// <summary>
    /// The execution mode of the rule used for evaluating variable values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleExecutionMode")]
    public RuleExecutionModeAmazonFraudDetectorOperationsApi? RuleExecutionMode { get; init; }

    /// <summary>
    /// The outcomes of the matched rule, based on the rule execution mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcomes")]
    public IReadOnlyList<string>? Outcomes { get; init; }

    /// <summary>
    /// Model versions that were evaluated for generating predictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatedModelVersions")]
    public IReadOnlyList<EvaluatedModelVersion>? EvaluatedModelVersions { get; init; }

    /// <summary>
    /// External (Amazon SageMaker) models that were evaluated for generating predictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluatedExternalModels")]
    public IReadOnlyList<EvaluatedExternalModel>? EvaluatedExternalModels { get; init; }

    /// <summary>
    /// The timestamp that defines when the prediction was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("predictionTimestamp")]
    public string? PredictionTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventPredictionMetadataResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && EventTypeName.ValueEquals(other.EventTypeName)
            && EntityId.ValueEquals(other.EntityId)
            && EntityType.ValueEquals(other.EntityType)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && DetectorId.ValueEquals(other.DetectorId)
            && DetectorVersionId.ValueEquals(other.DetectorVersionId)
            && DetectorVersionStatus.ValueEquals(other.DetectorVersionStatus)
            && EventVariables.ValueEquals(other.EventVariables)
            && Rules.ValueEquals(other.Rules)
            && RuleExecutionMode.ValueEquals(other.RuleExecutionMode)
            && Outcomes.ValueEquals(other.Outcomes)
            && EvaluatedModelVersions.ValueEquals(other.EvaluatedModelVersions)
            && EvaluatedExternalModels.ValueEquals(other.EvaluatedExternalModels)
            && PredictionTimestamp.ValueEquals(other.PredictionTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(EventTypeName);
        hash.AddValue(EntityId);
        hash.AddValue(EntityType);
        hash.AddValue(EventTimestamp);
        hash.AddValue(DetectorId);
        hash.AddValue(DetectorVersionId);
        hash.AddValue(DetectorVersionStatus);
        hash.AddValue(EventVariables);
        hash.AddValue(Rules);
        hash.AddValue(RuleExecutionMode);
        hash.AddValue(Outcomes);
        hash.AddValue(EvaluatedModelVersions);
        hash.AddValue(EvaluatedExternalModels);
        hash.AddValue(PredictionTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
