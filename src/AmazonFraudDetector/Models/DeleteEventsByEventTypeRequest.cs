using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DeleteEventsByEventTypeRequest
{
    /// <summary>
    /// The name of the event type.
    /// </summary>
    [JsonPropertyName("eventTypeName")]
    public required string EventTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
