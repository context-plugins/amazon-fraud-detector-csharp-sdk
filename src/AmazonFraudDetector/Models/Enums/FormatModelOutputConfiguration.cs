using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The format of the model output configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatModelOutputConfiguration>))]
public sealed class FormatModelOutputConfiguration : OpenStringEnum<FormatModelOutputConfiguration>
{
    private FormatModelOutputConfiguration(string value) : base(value)
    {
    }

    public static readonly FormatModelOutputConfiguration TextCsv = new("TEXT_CSV");

    public static readonly FormatModelOutputConfiguration ApplicationJsonlines = new("APPLICATION_JSONLINES");

    public TResult Match<TResult>(Func<TResult> onTextCsv,
        Func<TResult> onApplicationJsonlines,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TextCsv => onTextCsv(),
            _ when this == ApplicationJsonlines => onApplicationJsonlines(),
            _ => otherwise(Value)
        };

    public void Match(Action onTextCsv, Action onApplicationJsonlines, Action<string> otherwise)
    {
        if (this == TextCsv) onTextCsv();
        else if (this == ApplicationJsonlines) onApplicationJsonlines();
        else otherwise(Value);
    }
}
