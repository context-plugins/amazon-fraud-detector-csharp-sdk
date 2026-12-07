using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;
using AmazonFraudDetector.Models.Enums;

namespace AmazonFraudDetector.Models;

public record BatchImport
{
    /// <summary>
    /// The ID of the batch import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// The status of the batch import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The reason batch import job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// Timestamp of when the batch import job started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// Timestamp of when batch import job completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTime")]
    public string? CompletionTime { get; init; }

    /// <summary>
    /// The Amazon S3 location of your data file for batch import.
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
    /// The ARN of the IAM role to use for this job request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRoleArn")]
    public string? IamRoleArn { get; init; }

    /// <summary>
    /// The ARN of the batch import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The number of records processed by batch import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedRecordsCount")]
    public int? ProcessedRecordsCount { get; init; }

    /// <summary>
    /// The number of records that failed to import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRecordsCount")]
    public int? FailedRecordsCount { get; init; }

    /// <summary>
    /// The total number of records in the batch import job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRecordsCount")]
    public int? TotalRecordsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
