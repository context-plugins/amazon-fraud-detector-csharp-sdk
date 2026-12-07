using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The execution mode of the rule used for evaluating variable values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleExecutionModeAmazonFraudDetectorOperationsApi>))]
public sealed class RuleExecutionModeAmazonFraudDetectorOperationsApi : OpenStringEnum<RuleExecutionModeAmazonFraudDetectorOperationsApi>
{
    private RuleExecutionModeAmazonFraudDetectorOperationsApi(string value) : base(value)
    {
    }

    public static readonly RuleExecutionModeAmazonFraudDetectorOperationsApi AllMatched = new("ALL_MATCHED");

    public static readonly RuleExecutionModeAmazonFraudDetectorOperationsApi FirstMatched = new("FIRST_MATCHED");

    public TResult Match<TResult>(Func<TResult> onAllMatched,
        Func<TResult> onFirstMatched,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllMatched => onAllMatched(),
            _ when this == FirstMatched => onFirstMatched(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllMatched, Action onFirstMatched, Action<string> otherwise)
    {
        if (this == AllMatched) onAllMatched();
        else if (this == FirstMatched) onFirstMatched();
        else otherwise(Value);
    }
}
