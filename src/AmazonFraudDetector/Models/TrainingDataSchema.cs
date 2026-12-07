using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record TrainingDataSchema
{
    /// <summary>
    /// The training data schema variables.
    /// </summary>
    [JsonPropertyName("modelVariables")]
    public required IReadOnlyList<string> ModelVariables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labelSchema")]
    public LabelSchema? LabelSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrainingDataSchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelVariables.ValueEquals(other.ModelVariables)
            && LabelSchema.ValueEquals(other.LabelSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelVariables);
        hash.AddValue(LabelSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
