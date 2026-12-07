using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record DeleteModelVersionRequest
{
    /// <summary>
    /// The model ID of the model version to delete.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model type of the model version to delete.
    /// </summary>
    [JsonPropertyName("modelType")]
    public required ModelTypeDeleteModelVersionRequest ModelType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model version number of the model version to delete.
    /// </summary>
    [JsonPropertyName("modelVersionNumber")]
    public required string ModelVersionNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
