using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record ModelOutputConfiguration
{
    /// <summary>
    /// The format of the model output configuration.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatModelOutputConfiguration Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of JSON keys in response from SageMaker to the Amazon Fraud Detector variables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jsonKeyToVariableMap")]
    public IReadOnlyDictionary<string, string>? JsonKeyToVariableMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of CSV index values in the SageMaker response to the Amazon Fraud Detector variables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csvIndexToVariableMap")]
    public IReadOnlyDictionary<string, string>? CsvIndexToVariableMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModelOutputConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Format.ValueEquals(other.Format)
            && JsonKeyToVariableMap.ValueEquals(other.JsonKeyToVariableMap)
            && CsvIndexToVariableMap.ValueEquals(other.CsvIndexToVariableMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Format);
        hash.AddValue(JsonKeyToVariableMap);
        hash.AddValue(CsvIndexToVariableMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
