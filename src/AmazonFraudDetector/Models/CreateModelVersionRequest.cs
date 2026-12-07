using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record CreateModelVersionRequest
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
    /// The training data source location in Amazon S3.
    /// </summary>
    [JsonPropertyName("trainingDataSource")]
    public required TrainingDataSource TrainingDataSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("trainingDataSchema")]
    public required TrainingDataSchema TrainingDataSchema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalEventsDetail")]
    public ExternalEventsDetail? ExternalEventsDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestedEventsDetail")]
    public IngestedEventsDetail? IngestedEventsDetail { get; init; }

    /// <summary>
    /// A collection of key and value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateModelVersionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelId.ValueEquals(other.ModelId)
            && ModelType.ValueEquals(other.ModelType)
            && TrainingDataSource.ValueEquals(other.TrainingDataSource)
            && TrainingDataSchema.ValueEquals(other.TrainingDataSchema)
            && ExternalEventsDetail.ValueEquals(other.ExternalEventsDetail)
            && IngestedEventsDetail.ValueEquals(other.IngestedEventsDetail)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelId);
        hash.AddValue(ModelType);
        hash.AddValue(TrainingDataSource);
        hash.AddValue(TrainingDataSchema);
        hash.AddValue(ExternalEventsDetail);
        hash.AddValue(IngestedEventsDetail);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
