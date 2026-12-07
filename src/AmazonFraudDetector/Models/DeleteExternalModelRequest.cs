using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DeleteExternalModelRequest
{
    /// <summary>
    /// The endpoint of the Amazon Sagemaker model to delete.
    /// </summary>
    [JsonPropertyName("modelEndpoint")]
    public required string ModelEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
