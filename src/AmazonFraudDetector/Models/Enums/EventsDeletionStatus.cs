using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The deletion status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventsDeletionStatus>))]
public sealed class EventsDeletionStatus : OpenStringEnum<EventsDeletionStatus>
{
    private EventsDeletionStatus(string value) : base(value)
    {
    }

    public static readonly EventsDeletionStatus InProgressInitializing = new("IN_PROGRESS_INITIALIZING");

    public static readonly EventsDeletionStatus InProgress = new("IN_PROGRESS");

    public static readonly EventsDeletionStatus CancelInProgress = new("CANCEL_IN_PROGRESS");

    public static readonly EventsDeletionStatus Canceled = new("CANCELED");

    public static readonly EventsDeletionStatus Complete = new("COMPLETE");

    public static readonly EventsDeletionStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgressInitializing,
        Func<TResult> onInProgress,
        Func<TResult> onCancelInProgress,
        Func<TResult> onCanceled,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgressInitializing => onInProgressInitializing(),
            _ when this == InProgress => onInProgress(),
            _ when this == CancelInProgress => onCancelInProgress(),
            _ when this == Canceled => onCanceled(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgressInitializing,
        Action onInProgress,
        Action onCancelInProgress,
        Action onCanceled,
        Action onComplete,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgressInitializing) onInProgressInitializing();
        else if (this == InProgress) onInProgress();
        else if (this == CancelInProgress) onCancelInProgress();
        else if (this == Canceled) onCanceled();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
