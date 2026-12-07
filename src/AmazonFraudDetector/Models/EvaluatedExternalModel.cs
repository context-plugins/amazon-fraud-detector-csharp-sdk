using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record EvaluatedExternalModel
{
    /// <summary>
    /// The endpoint of the external (Amazon Sagemaker) model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelEndpoint")]
    public string? ModelEndpoint { get; init; }

    /// <summary>
    /// Indicates whether event variables were used to generate predictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useEventVariables")]
    public bool? UseEventVariables { get; init; }

    /// <summary>
    /// Input variables use for generating predictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputVariables")]
    public IReadOnlyDictionary<string, string>? InputVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Output variables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputVariables")]
    public IReadOnlyDictionary<string, string>? OutputVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluatedExternalModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelEndpoint.ValueEquals(other.ModelEndpoint)
            && UseEventVariables.ValueEquals(other.UseEventVariables)
            && InputVariables.ValueEquals(other.InputVariables)
            && OutputVariables.ValueEquals(other.OutputVariables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelEndpoint);
        hash.AddValue(UseEventVariables);
        hash.AddValue(InputVariables);
        hash.AddValue(OutputVariables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
