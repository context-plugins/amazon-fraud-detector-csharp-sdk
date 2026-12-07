using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The model version training data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrainingDataSourceModelVersionDetail>))]
public sealed class TrainingDataSourceModelVersionDetail : OpenStringEnum<TrainingDataSourceModelVersionDetail>
{
    private TrainingDataSourceModelVersionDetail(string value) : base(value)
    {
    }

    public static readonly TrainingDataSourceModelVersionDetail ExternalEvents = new("EXTERNAL_EVENTS");

    public static readonly TrainingDataSourceModelVersionDetail IngestedEvents = new("INGESTED_EVENTS");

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
