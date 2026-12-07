using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DeleteDetectorVersionRequest
{
    /// <summary>
    /// The ID of the parent detector for the detector version to delete.
    /// </summary>
    [JsonPropertyName("detectorId")]
    public required string DetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the detector version to delete.
    /// </summary>
    [JsonPropertyName("detectorVersionId")]
    public required string DetectorVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
