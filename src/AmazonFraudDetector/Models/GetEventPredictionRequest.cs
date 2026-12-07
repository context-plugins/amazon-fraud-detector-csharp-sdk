using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record GetEventPredictionRequest
{
    /// <summary>
    /// The detector ID.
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersionId")]
    public string? DetectorVersionId { get; init; }

    /// <summary>
    /// The unique ID used to identify the event.
    /// </summary>
    [JsonPropertyName("eventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event type associated with the detector specified for the prediction.
    /// </summary>
    [JsonPropertyName("eventTypeName")]
    public required string EventTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity type (associated with the detector's event type) and specific entity ID representing who performed the event. If an entity id is not available, use "UNKNOWN."
    /// </summary>
    [JsonPropertyName("entities")]
    public required IReadOnlyList<Entity> Entities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Timestamp that defines when the event under evaluation occurred. The timestamp must be specified using ISO 8601 standard in UTC.
    /// </summary>
    [JsonPropertyName("eventTimestamp")]
    public required string EventTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Names of the event type's variables you defined in Amazon Fraud Detector to represent data elements and their corresponding values for the event you are sending for evaluation. You must provide at least one eventVariable To ensure most accurate fraud prediction and to simplify your data preparation, Amazon Fraud Detector will replace all missing variables or values as follows: For Amazon Fraud Detector trained models: If a null value is provided explicitly for a variable or if a variable is missing, model will replace the null value or the missing variable (no variable name in the eventVariabl
    /// </summary>
    [JsonPropertyName("eventVariables")]
    public required IReadOnlyDictionary<string, string> EventVariables
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon SageMaker model endpoint input data blobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModelEndpointDataBlobs")]
    public IReadOnlyDictionary<string, ModelEndpointDataBlob>? ExternalModelEndpointDataBlobs
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventPredictionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && DetectorVersionId.ValueEquals(other.DetectorVersionId)
            && EventId.ValueEquals(other.EventId)
            && EventTypeName.ValueEquals(other.EventTypeName)
            && Entities.ValueEquals(other.Entities)
            && EventTimestamp.ValueEquals(other.EventTimestamp)
            && EventVariables.ValueEquals(other.EventVariables)
            && ExternalModelEndpointDataBlobs.ValueEquals(other.ExternalModelEndpointDataBlobs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(DetectorVersionId);
        hash.AddValue(EventId);
        hash.AddValue(EventTypeName);
        hash.AddValue(Entities);
        hash.AddValue(EventTimestamp);
        hash.AddValue(EventVariables);
        hash.AddValue(ExternalModelEndpointDataBlobs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
