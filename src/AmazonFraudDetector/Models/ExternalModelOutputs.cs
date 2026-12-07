using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record ExternalModelOutputs
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModel")]
    public ExternalModelSummary? ExternalModel { get; init; }

    /// <summary>
    /// The fraud prediction scores from Amazon SageMaker model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputs")]
    public IReadOnlyDictionary<string, string>? Outputs
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalModelOutputs? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExternalModel.ValueEquals(other.ExternalModel)
            && Outputs.ValueEquals(other.Outputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExternalModel);
        hash.AddValue(Outputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
