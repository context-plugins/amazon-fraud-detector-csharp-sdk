using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record UpdateModelVersionStatusRequest
{
    /// <summary>
    /// The model ID of the model version to update.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model type.
    /// </summary>
    [JsonPropertyName("modelType")]
    public required ModelType ModelType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model version number.
    /// </summary>
    [JsonPropertyName("modelVersionNumber")]
    public required string ModelVersionNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The model version status.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateModelVersionStatusRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
