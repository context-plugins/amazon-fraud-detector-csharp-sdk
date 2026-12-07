using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record UpdateModelRequest
{
    /// <summary>
    /// The model ID.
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
    /// The new model description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
