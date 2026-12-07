using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DeleteDetectorRequest
{
    /// <summary>
    /// The ID of the detector to delete.
    /// </summary>
    [JsonPropertyName("detectorId")]
    public required string DetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
