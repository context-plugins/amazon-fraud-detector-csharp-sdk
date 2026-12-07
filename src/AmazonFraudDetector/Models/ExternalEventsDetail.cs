using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record ExternalEventsDetail
{
    /// <summary>
    /// The Amazon S3 bucket location for the data.
    /// </summary>
    [JsonPropertyName("dataLocation")]
    public required string DataLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the role that provides Amazon Fraud Detector access to the data location.
    /// </summary>
    [JsonPropertyName("dataAccessRoleArn")]
    public required string DataAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
