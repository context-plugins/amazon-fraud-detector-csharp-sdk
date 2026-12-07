using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record DescribeDetectorResult
{
    /// <summary>
    /// The detector ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorId")]
    public string? DetectorId { get; init; }

    /// <summary>
    /// The status and description for each detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersionSummaries")]
    public IReadOnlyList<DetectorVersionSummary>? DetectorVersionSummaries { get; init; }

    /// <summary>
    /// The next token to be used for subsequent requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The detector ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDetectorResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && DetectorVersionSummaries.ValueEquals(other.DetectorVersionSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(DetectorVersionSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
