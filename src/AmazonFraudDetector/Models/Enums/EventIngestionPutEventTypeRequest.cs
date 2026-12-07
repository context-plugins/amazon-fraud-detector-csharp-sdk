using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// Specifies if ingestion is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventIngestionPutEventTypeRequest>))]
public sealed class EventIngestionPutEventTypeRequest : OpenStringEnum<EventIngestionPutEventTypeRequest>
{
    private EventIngestionPutEventTypeRequest(string value) : base(value)
    {
    }

    public static readonly EventIngestionPutEventTypeRequest Enabled = new("ENABLED");

    public static readonly EventIngestionPutEventTypeRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
