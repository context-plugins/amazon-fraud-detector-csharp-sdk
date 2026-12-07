using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The training data source location in Amazon S3.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrainingDataSource>))]
public sealed class TrainingDataSource : OpenStringEnum<TrainingDataSource>
{
    private TrainingDataSource(string value) : base(value)
    {
    }

    public static readonly TrainingDataSource ExternalEvents = new("EXTERNAL_EVENTS");

    public static readonly TrainingDataSource IngestedEvents = new("INGESTED_EVENTS");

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
