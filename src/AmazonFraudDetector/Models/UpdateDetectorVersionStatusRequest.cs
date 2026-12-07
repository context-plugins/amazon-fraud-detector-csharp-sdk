using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record UpdateDetectorVersionStatusRequest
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
    [JsonPropertyName("detectorVersionId")]
    public required string DetectorVersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new status. The only supported values are ACTIVE and INACTIVE
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonFraudDetectorOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
