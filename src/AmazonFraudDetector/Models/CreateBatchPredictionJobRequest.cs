using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Extensions;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record CreateBatchPredictionJobRequest
{
    /// <summary>
    /// The ID of the batch prediction job.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 location of your training file.
    /// </summary>
    [JsonPropertyName("inputPath")]
    public required string InputPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 location of your output file.
    /// </summary>
    [JsonPropertyName("outputPath")]
    public required string OutputPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the event type.
    /// </summary>
    [JsonPropertyName("eventTypeName")]
    public required string EventTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the detector.
    /// </summary>
    [JsonPropertyName("detectorName")]
    public required string DetectorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersion")]
    public string? DetectorVersion { get; init; }

    /// <summary>
    /// The ARN of the IAM role to use for this job request. The IAM Role must have read permissions to your input S3 bucket and write permissions to your output S3 bucket. For more information about bucket permissions, see User policy examples in the Amazon S3 User Guide.
    /// </summary>
    [JsonPropertyName("iamRoleArn")]
    public required string IamRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A collection of key and value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBatchPredictionJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && InputPath.ValueEquals(other.InputPath)
            && OutputPath.ValueEquals(other.OutputPath)
            && EventTypeName.ValueEquals(other.EventTypeName)
            && DetectorName.ValueEquals(other.DetectorName)
            && DetectorVersion.ValueEquals(other.DetectorVersion)
            && IamRoleArn.ValueEquals(other.IamRoleArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(InputPath);
        hash.AddValue(OutputPath);
        hash.AddValue(EventTypeName);
        hash.AddValue(DetectorName);
        hash.AddValue(DetectorVersion);
        hash.AddValue(IamRoleArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
