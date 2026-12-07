using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The data type of the variable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeCreateVariableRequest>))]
public sealed class DataTypeCreateVariableRequest : OpenStringEnum<DataTypeCreateVariableRequest>
{
    private DataTypeCreateVariableRequest(string value) : base(value)
    {
    }

    public static readonly DataTypeCreateVariableRequest String = new("STRING");

    public static readonly DataTypeCreateVariableRequest Integer = new("INTEGER");

    public static readonly DataTypeCreateVariableRequest Float = new("FLOAT");

    public static readonly DataTypeCreateVariableRequest Boolean = new("BOOLEAN");

    public static readonly DataTypeCreateVariableRequest Datetime = new("DATETIME");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onInteger,
        Func<TResult> onFloat,
        Func<TResult> onBoolean,
        Func<TResult> onDatetime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Integer => onInteger(),
            _ when this == Float => onFloat(),
            _ when this == Boolean => onBoolean(),
            _ when this == Datetime => onDatetime(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onInteger,
        Action onFloat,
        Action onBoolean,
        Action onDatetime,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Integer) onInteger();
        else if (this == Float) onFloat();
        else if (this == Boolean) onBoolean();
        else if (this == Datetime) onDatetime();
        else otherwise(Value);
    }
}
