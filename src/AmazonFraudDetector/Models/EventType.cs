using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record EventType
{
    /// <summary>
    /// The event type name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The event type description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The event type event variables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventVariables")]
    public IReadOnlyList<string>? EventVariables { get; init; }

    /// <summary>
    /// The event type labels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyList<string>? Labels { get; init; }

    /// <summary>
    /// The event type entity types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityTypes")]
    public IReadOnlyList<string>? EntityTypes { get; init; }

    /// <summary>
    /// If Enabled, Amazon Fraud Detector stores event data when you generate a prediction and uses that data to update calculated variables in near real-time. Amazon Fraud Detector uses this data, known as INGESTED_EVENTS, to train your model and improve fraud predictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventIngestion")]
    public EventIngestion? EventIngestion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestedEventStatistics")]
    public IngestedEventStatistics? IngestedEventStatistics { get; init; }

    /// <summary>
    /// Timestamp of when the event type was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    /// <summary>
    /// Timestamp of when the event type was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTime")]
    public string? CreatedTime { get; init; }

    /// <summary>
    /// The entity type ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventOrchestration")]
    public EventOrchestration? EventOrchestration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EventVariables.ValueEquals(other.EventVariables)
            && Labels.ValueEquals(other.Labels)
            && EntityTypes.ValueEquals(other.EntityTypes)
            && EventIngestion.ValueEquals(other.EventIngestion)
            && IngestedEventStatistics.ValueEquals(other.IngestedEventStatistics)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && Arn.ValueEquals(other.Arn)
            && EventOrchestration.ValueEquals(other.EventOrchestration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EventVariables);
        hash.AddValue(Labels);
        hash.AddValue(EntityTypes);
        hash.AddValue(EventIngestion);
        hash.AddValue(IngestedEventStatistics);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(CreatedTime);
        hash.AddValue(Arn);
        hash.AddValue(EventOrchestration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
