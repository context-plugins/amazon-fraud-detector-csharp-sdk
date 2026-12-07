using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The new status. The only supported values are ACTIVE and INACTIVE
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonFraudDetectorOperationsApi>))]
public sealed class StatusAmazonFraudDetectorOperationsApi : OpenStringEnum<StatusAmazonFraudDetectorOperationsApi>
{
    private StatusAmazonFraudDetectorOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonFraudDetectorOperationsApi Draft = new("DRAFT");

    public static readonly StatusAmazonFraudDetectorOperationsApi Active = new("ACTIVE");

    public static readonly StatusAmazonFraudDetectorOperationsApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
