using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DeleteEventTypeRequest
{
    /// <summary>
    /// The name of the event type to delete.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
