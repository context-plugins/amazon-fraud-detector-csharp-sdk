using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The format of the model input configuration. The format differs depending on if it is passed through to SageMaker or constructed by Amazon Fraud Detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format TextCsv = new("TEXT_CSV");

    public static readonly Format ApplicationJson = new("APPLICATION_JSON");

    public TResult Match<TResult>(Func<TResult> onTextCsv,
        Func<TResult> onApplicationJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TextCsv => onTextCsv(),
            _ when this == ApplicationJson => onApplicationJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onTextCsv, Action onApplicationJson, Action<string> otherwise)
    {
        if (this == TextCsv) onTextCsv();
        else if (this == ApplicationJson) onApplicationJson();
        else otherwise(Value);
    }
}
