using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The data source of the variable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSource>))]
public sealed class DataSource : OpenStringEnum<DataSource>
{
    private DataSource(string value) : base(value)
    {
    }

    public static readonly DataSource Event = new("EVENT");

    public static readonly DataSource ModelScore = new("MODEL_SCORE");

    public static readonly DataSource ExternalModelScore = new("EXTERNAL_MODEL_SCORE");

    public TResult Match<TResult>(Func<TResult> onEvent,
        Func<TResult> onModelScore,
        Func<TResult> onExternalModelScore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Event => onEvent(),
            _ when this == ModelScore => onModelScore(),
            _ when this == ExternalModelScore => onExternalModelScore(),
            _ => otherwise(Value)
        };

    public void Match(Action onEvent, Action onModelScore, Action onExternalModelScore, Action<string> otherwise)
    {
        if (this == Event) onEvent();
        else if (this == ModelScore) onModelScore();
        else if (this == ExternalModelScore) onExternalModelScore();
        else otherwise(Value);
    }
}
