using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record IngestedEventStatistics
{
    /// <summary>
    /// The number of stored events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfEvents")]
    public int? NumberOfEvents { get; init; }

    /// <summary>
    /// The total size of the stored events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventDataSizeInBytes")]
    public int? EventDataSizeInBytes { get; init; }

    /// <summary>
    /// The oldest stored event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leastRecentEvent")]
    public string? LeastRecentEvent { get; init; }

    /// <summary>
    /// The newest stored event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mostRecentEvent")]
    public string? MostRecentEvent { get; init; }

    /// <summary>
    /// Timestamp of when the stored event was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public string? LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
