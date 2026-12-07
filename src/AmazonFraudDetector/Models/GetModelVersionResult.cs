using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record GetModelVersionResult
{
    /// <summary>
    /// The model ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelId")]
    public string? ModelId { get; init; }

    /// <summary>
    /// The model type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelType")]
    public ModelType? ModelType { get; init; }

    /// <summary>
    /// The model version number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersionNumber")]
    public string? ModelVersionNumber { get; init; }

    /// <summary>
    /// The training data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingDataSource")]
    public TrainingDataSourceGetModelVersionResult? TrainingDataSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingDataSchema")]
    public TrainingDataSchema? TrainingDataSchema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalEventsDetail")]
    public ExternalEventsDetail? ExternalEventsDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestedEventsDetail")]
    public IngestedEventsDetail? IngestedEventsDetail { get; init; }

    /// <summary>
    /// The model version status. Possible values are: TRAINING_IN_PROGRESS TRAINING_COMPLETE ACTIVATE_REQUESTED ACTIVATE_IN_PROGRESS ACTIVE INACTIVATE_REQUESTED INACTIVATE_IN_PROGRESS INACTIVE ERROR
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The model version ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
