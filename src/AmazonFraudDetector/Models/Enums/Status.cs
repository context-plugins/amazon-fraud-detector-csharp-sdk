using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The status of the batch import job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status InProgressInitializing = new("IN_PROGRESS_INITIALIZING");

    public static readonly Status InProgress = new("IN_PROGRESS");

    public static readonly Status CancelInProgress = new("CANCEL_IN_PROGRESS");

    public static readonly Status Canceled = new("CANCELED");

    public static readonly Status Complete = new("COMPLETE");

    public static readonly Status Failed = new("FAILED");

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
