using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The action to take for unlabeled events. Use IGNORE if you want the unlabeled events to be ignored. This is recommended when the majority of the events in the dataset are labeled. Use FRAUD if you want to categorize all unlabeled events as “Fraud”. This is recommended when most of the events in your dataset are fraudulent. Use LEGIT if you want to categorize all unlabeled events as “Legit”. This is recommended when most of the events in your dataset are legitimate. Use AUTO if you want Amazon Fraud Detector to decide how to use the unlabeled data. This is recommended when there is significant
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnlabeledEventsTreatment>))]
public sealed class UnlabeledEventsTreatment : OpenStringEnum<UnlabeledEventsTreatment>
{
    private UnlabeledEventsTreatment(string value) : base(value)
    {
    }

    public static readonly UnlabeledEventsTreatment Ignore = new("IGNORE");

    public static readonly UnlabeledEventsTreatment Fraud = new("FRAUD");

    public static readonly UnlabeledEventsTreatment Legit = new("LEGIT");

    public static readonly UnlabeledEventsTreatment Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onIgnore,
        Func<TResult> onFraud,
        Func<TResult> onLegit,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignore => onIgnore(),
            _ when this == Fraud => onFraud(),
            _ when this == Legit => onLegit(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnore, Action onFraud, Action onLegit, Action onAuto, Action<string> otherwise)
    {
        if (this == Ignore) onIgnore();
        else if (this == Fraud) onFraud();
        else if (this == Legit) onLegit();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
