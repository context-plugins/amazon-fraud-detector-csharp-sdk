using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The source of the model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelSource>))]
public sealed class ModelSource : OpenStringEnum<ModelSource>
{
    private ModelSource(string value) : base(value)
    {
    }

    public static readonly ModelSource Sagemaker = new("SAGEMAKER");

    public TResult Match<TResult>(Func<TResult> onSagemaker, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sagemaker => onSagemaker(),
            _ => otherwise(Value)
        };

    public void Match(Action onSagemaker, Action<string> otherwise)
    {
        if (this == Sagemaker) onSagemaker();
        else otherwise(Value);
    }
}
