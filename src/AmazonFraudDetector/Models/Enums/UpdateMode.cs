using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The update mode (type). Use APPEND if you are adding elements to the list. Use REPLACE if you replacing existing elements in the list. Use REMOVE if you are removing elements from the list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateMode>))]
public sealed class UpdateMode : OpenStringEnum<UpdateMode>
{
    private UpdateMode(string value) : base(value)
    {
    }

    public static readonly UpdateMode Replace = new("REPLACE");

    public static readonly UpdateMode Append = new("APPEND");

    public static readonly UpdateMode Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onReplace,
        Func<TResult> onAppend,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replace => onReplace(),
            _ when this == Append => onAppend(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplace, Action onAppend, Action onRemove, Action<string> otherwise)
    {
        if (this == Replace) onReplace();
        else if (this == Append) onAppend();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
