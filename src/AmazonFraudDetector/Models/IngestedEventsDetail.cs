using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Models;

public record IngestedEventsDetail
{
    [JsonPropertyName("ingestedEventsTimeWindow")]
    public required IngestedEventsTimeWindow IngestedEventsTimeWindow
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
