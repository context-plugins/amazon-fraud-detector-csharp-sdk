using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The detector version status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonFraudDetectorDetectorsApi>))]
public sealed class StatusAmazonFraudDetectorDetectorsApi : OpenStringEnum<StatusAmazonFraudDetectorDetectorsApi>
{
    private StatusAmazonFraudDetectorDetectorsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonFraudDetectorDetectorsApi Draft = new("DRAFT");

    public static readonly StatusAmazonFraudDetectorDetectorsApi Active = new("ACTIVE");

    public static readonly StatusAmazonFraudDetectorDetectorsApi Inactive = new("INACTIVE");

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
