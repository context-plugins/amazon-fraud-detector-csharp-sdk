using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The rule language.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Language>))]
public sealed class Language : OpenStringEnum<Language>
{
    private Language(string value) : base(value)
    {
    }

    public static readonly Language Detectorpl = new("DETECTORPL");

    public TResult Match<TResult>(Func<TResult> onDetectorpl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Detectorpl => onDetectorpl(),
            _ => otherwise(Value)
        };

    public void Match(Action onDetectorpl, Action<string> otherwise)
    {
        if (this == Detectorpl) onDetectorpl();
        else otherwise(Value);
    }
}
