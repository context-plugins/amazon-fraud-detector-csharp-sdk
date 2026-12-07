using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record LogOddsMetric
{
    /// <summary>
    /// The name of the variable.
    /// </summary>
    [JsonPropertyName("variableName")]
    public required string VariableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of variable.
    /// </summary>
    [JsonPropertyName("variableType")]
    public required string VariableType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relative importance of the variable. For more information, see Model variable importance.
    /// </summary>
    [JsonPropertyName("variableImportance")]
    public required double VariableImportance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
