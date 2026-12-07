using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record Event
{
    /// <summary>
    /// The event ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventId")]
    public string? EventId { get; init; }

    /// <summary>
    /// The event type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeName")]
    public string? EventTypeName { get; init; }

    /// <summary>
    /// The timestamp that defines when the event under evaluation occurred. The timestamp must be specified using ISO 8601 standard in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTimestamp")]
    public string? EventTimestamp { get; init; }

    /// <summary>
    /// Names of the event type's variables you defined in Amazon Fraud Detector to represent data elements and their corresponding values for the event you are sending for evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventVariables")]
    public IReadOnlyDictionary<string, string>? EventVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The label associated with the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentLabel")]
    public string? CurrentLabel { get; init; }

    /// <summary>
    /// The timestamp associated with the label to update. The timestamp must be specified using ISO 8601 standard in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labelTimestamp")]
    public string? LabelTimestamp { get; init; }

    /// <summary>
    /// The event entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entities")]
    public IReadOnlyList<Entity>? Entities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && EventTypeName.ValueEquals(other.EventTypeName)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && EventVariables.ValueEquals(other.EventVariables)
            && CurrentLabel.ValueEquals(other.CurrentLabel)
            && LabelTimestamp.ValueEquals(other.LabelTimestamp)
            && Entities.ValueEquals(other.Entities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(EventTypeName);
        hash.AddValue(EventTimestamp);
        hash.AddValue(EventVariables);
        hash.AddValue(CurrentLabel);
        hash.AddValue(LabelTimestamp);
        hash.AddValue(Entities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
