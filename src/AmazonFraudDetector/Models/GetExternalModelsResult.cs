using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record GetExternalModelsResult
{
    /// <summary>
    /// Gets the Amazon SageMaker models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalModels")]
    public IReadOnlyList<ExternalModel>? ExternalModels { get; init; }

    /// <summary>
    /// The next page token to be used in subsequent requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetExternalModelsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExternalModels.ValueEquals(other.ExternalModels)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExternalModels);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
