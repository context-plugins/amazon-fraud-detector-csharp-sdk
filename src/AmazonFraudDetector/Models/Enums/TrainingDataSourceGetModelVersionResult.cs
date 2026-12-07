using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The training data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrainingDataSourceGetModelVersionResult>))]
public sealed class TrainingDataSourceGetModelVersionResult : OpenStringEnum<TrainingDataSourceGetModelVersionResult>
{
    private TrainingDataSourceGetModelVersionResult(string value) : base(value)
    {
    }

    public static readonly TrainingDataSourceGetModelVersionResult ExternalEvents = new("EXTERNAL_EVENTS");

    public static readonly TrainingDataSourceGetModelVersionResult IngestedEvents = new("INGESTED_EVENTS");

    public TResult Match<TResult>(Func<TResult> onExternalEvents,
        Func<TResult> onIngestedEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExternalEvents => onExternalEvents(),
            _ when this == IngestedEvents => onIngestedEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onExternalEvents, Action onIngestedEvents, Action<string> otherwise)
    {
        if (this == ExternalEvents) onExternalEvents();
        else if (this == IngestedEvents) onIngestedEvents();
        else otherwise(Value);
    }
}
