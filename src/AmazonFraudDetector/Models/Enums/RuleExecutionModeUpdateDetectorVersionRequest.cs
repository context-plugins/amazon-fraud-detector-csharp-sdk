using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The rule execution mode to add to the detector. If you specify FIRST_MATCHED, Amazon Fraud Detector evaluates rules sequentially, first to last, stopping at the first matched rule. Amazon Fraud dectector then provides the outcomes for that single rule. If you specifiy ALL_MATCHED, Amazon Fraud Detector evaluates all rules and returns the outcomes for all matched rules. You can define and edit the rule mode at the detector version level, when it is in draft status. The default behavior is FIRST_MATCHED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleExecutionModeUpdateDetectorVersionRequest>))]
public sealed class RuleExecutionModeUpdateDetectorVersionRequest : OpenStringEnum<RuleExecutionModeUpdateDetectorVersionRequest>
{
    private RuleExecutionModeUpdateDetectorVersionRequest(string value) : base(value)
    {
    }

    public static readonly RuleExecutionModeUpdateDetectorVersionRequest AllMatched = new("ALL_MATCHED");

    public static readonly RuleExecutionModeUpdateDetectorVersionRequest FirstMatched = new("FIRST_MATCHED");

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
