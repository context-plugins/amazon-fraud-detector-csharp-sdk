using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The source of the data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSourceCreateVariableRequest>))]
public sealed class DataSourceCreateVariableRequest : OpenStringEnum<DataSourceCreateVariableRequest>
{
    private DataSourceCreateVariableRequest(string value) : base(value)
    {
    }

    public static readonly DataSourceCreateVariableRequest Event = new("EVENT");

    public static readonly DataSourceCreateVariableRequest ModelScore = new("MODEL_SCORE");

    public static readonly DataSourceCreateVariableRequest ExternalModelScore = new("EXTERNAL_MODEL_SCORE");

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
