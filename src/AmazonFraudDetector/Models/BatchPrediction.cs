using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record BatchPrediction
{
    /// <summary>
    /// The job ID for the batch prediction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// The batch prediction status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonFraudDetectorBatchPredictionJobApi? Status { get; init; }

    /// <summary>
    /// The reason a batch prediction job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// Timestamp of when the batch prediction job started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// Timestamp of when the batch prediction job completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTime")]
    public string? CompletionTime { get; init; }

    /// <summary>
    /// Timestamp of most recent heartbeat indicating the batch prediction job was making progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastHeartbeatTime")]
    public string? LastHeartbeatTime { get; init; }

    /// <summary>
    /// The Amazon S3 location of your training file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputPath")]
    public string? InputPath { get; init; }

    /// <summary>
    /// The Amazon S3 location of your output file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputPath")]
    public string? OutputPath { get; init; }

    /// <summary>
    /// The name of the event type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeName")]
    public string? EventTypeName { get; init; }

    /// <summary>
    /// The name of the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorName")]
    public string? DetectorName { get; init; }

    /// <summary>
    /// The detector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorVersion")]
    public string? DetectorVersion { get; init; }

    /// <summary>
    /// The ARN of the IAM role to use for this job request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRoleArn")]
    public string? IamRoleArn { get; init; }

    /// <summary>
    /// The ARN of batch prediction job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The number of records processed by the batch prediction job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedRecordsCount")]
    public int? ProcessedRecordsCount { get; init; }

    /// <summary>
    /// The total number of records in the batch prediction job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRecordsCount")]
    public int? TotalRecordsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
