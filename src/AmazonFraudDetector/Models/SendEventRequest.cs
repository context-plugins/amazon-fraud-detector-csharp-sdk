using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record SendEventRequest
{
    /// <summary>
    /// The event ID to upload.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event type name of the event.
    /// </summary>
    [JsonPropertyName("eventTypeName")]
    public required string EventTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp that defines when the event under evaluation occurred. The timestamp must be specified using ISO 8601 standard in UTC.
    /// </summary>
    [JsonPropertyName("eventTimestamp")]
    public required string EventTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Names of the event type's variables you defined in Amazon Fraud Detector to represent data elements and their corresponding values for the event you are sending for evaluation.
    /// </summary>
    [JsonPropertyName("eventVariables")]
    public required IReadOnlyDictionary<string, string> EventVariables
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The label to associate with the event. Required if specifying labelTimestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedLabel")]
    public string? AssignedLabel { get; init; }

    /// <summary>
    /// The timestamp associated with the label. Required if specifying assignedLabel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labelTimestamp")]
    public string? LabelTimestamp { get; init; }

    /// <summary>
    /// An array of entities.
    /// </summary>
    [JsonPropertyName("entities")]
    public required IReadOnlyList<Entity> Entities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SendEventRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && EventTypeName.ValueEquals(other.EventTypeName)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && EventVariables.ValueEquals(other.EventVariables)
            && AssignedLabel.ValueEquals(other.AssignedLabel)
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
        hash.AddValue(AssignedLabel);
        hash.AddValue(LabelTimestamp);
        hash.AddValue(Entities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
