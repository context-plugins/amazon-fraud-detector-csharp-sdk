using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record CancelBatchPredictionJobRequest
{
    /// <summary>
    /// The ID of the batch prediction job to cancel.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
