using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DataValidationMetrics
{
    /// <summary>
    /// The file-specific model training data validation messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileLevelMessages")]
    public IReadOnlyList<FileValidationMessage>? FileLevelMessages { get; init; }

    /// <summary>
    /// The field-specific model training validation messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldLevelMessages")]
    public IReadOnlyList<FieldValidationMessage>? FieldLevelMessages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataValidationMetrics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FileLevelMessages.ValueEquals(other.FileLevelMessages)
            && FieldLevelMessages.ValueEquals(other.FieldLevelMessages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FileLevelMessages);
        hash.AddValue(FieldLevelMessages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
