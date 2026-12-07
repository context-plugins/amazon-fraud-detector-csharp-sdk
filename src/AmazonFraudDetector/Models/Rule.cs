using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record Rule
{
    /// <summary>
    /// The detector for which the rule is associated.
    /// </summary>
    [JsonPropertyName("detectorId")]
    public required string DetectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule ID.
    /// </summary>
    [JsonPropertyName("ruleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The rule version.
    /// </summary>
    [JsonPropertyName("ruleVersion")]
    public required string RuleVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
