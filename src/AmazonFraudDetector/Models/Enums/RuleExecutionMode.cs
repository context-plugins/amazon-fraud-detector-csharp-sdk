using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The rule execution mode for the rules included in the detector version. You can define and edit the rule mode at the detector version level, when it is in draft status. If you specify FIRST_MATCHED, Amazon Fraud Detector evaluates rules sequentially, first to last, stopping at the first matched rule. Amazon Fraud dectector then provides the outcomes for that single rule. If you specifiy ALL_MATCHED, Amazon Fraud Detector evaluates all rules and returns the outcomes for all matched rules. The default behavior is FIRST_MATCHED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleExecutionMode>))]
public sealed class RuleExecutionMode : OpenStringEnum<RuleExecutionMode>
{
    private RuleExecutionMode(string value) : base(value)
    {
    }

    public static readonly RuleExecutionMode AllMatched = new("ALL_MATCHED");

    public static readonly RuleExecutionMode FirstMatched = new("FIRST_MATCHED");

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
