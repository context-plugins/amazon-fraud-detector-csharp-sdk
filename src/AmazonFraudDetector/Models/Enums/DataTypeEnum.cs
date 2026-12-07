using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The data type of the variable. For more information see Variable types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeEnum>))]
public sealed class DataTypeEnum : OpenStringEnum<DataTypeEnum>
{
    private DataTypeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeEnum String = new("STRING");

    public static readonly DataTypeEnum Integer = new("INTEGER");

    public static readonly DataTypeEnum Float = new("FLOAT");

    public static readonly DataTypeEnum Boolean = new("BOOLEAN");

    public static readonly DataTypeEnum Datetime = new("DATETIME");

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
