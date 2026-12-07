using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record GetEventPredictionMetadataRequest
{
    /// <summary>
    /// The event ID.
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
    [JsonPropertyName("detectorVersionId")]
    public required string DetectorVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp that defines when the prediction was generated. The timestamp must be specified using ISO 8601 standard in UTC. We recommend calling ListEventPredictions first, and using the predictionTimestamp value in the response to provide an accurate prediction timestamp value.
    /// </summary>
    [JsonPropertyName("predictionTimestamp")]
    public required string PredictionTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
