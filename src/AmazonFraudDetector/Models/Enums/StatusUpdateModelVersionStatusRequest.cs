using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The model version status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateModelVersionStatusRequest>))]
public sealed class StatusUpdateModelVersionStatusRequest : OpenStringEnum<StatusUpdateModelVersionStatusRequest>
{
    private StatusUpdateModelVersionStatusRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateModelVersionStatusRequest Active = new("ACTIVE");

    public static readonly StatusUpdateModelVersionStatusRequest Inactive = new("INACTIVE");

    public static readonly StatusUpdateModelVersionStatusRequest TrainingCancelled = new("TRAINING_CANCELLED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onTrainingCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == TrainingCancelled => onTrainingCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onTrainingCancelled, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == TrainingCancelled) onTrainingCancelled();
        else otherwise(Value);
    }
}
