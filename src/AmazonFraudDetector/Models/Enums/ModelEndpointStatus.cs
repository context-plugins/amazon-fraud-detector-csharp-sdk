using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The Amazon Fraud Detector status for the external model endpoint
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelEndpointStatus>))]
public sealed class ModelEndpointStatus : OpenStringEnum<ModelEndpointStatus>
{
    private ModelEndpointStatus(string value) : base(value)
    {
    }

    public static readonly ModelEndpointStatus Associated = new("ASSOCIATED");

    public static readonly ModelEndpointStatus Dissociated = new("DISSOCIATED");

    public TResult Match<TResult>(Func<TResult> onAssociated,
        Func<TResult> onDissociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associated => onAssociated(),
            _ when this == Dissociated => onDissociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociated, Action onDissociated, Action<string> otherwise)
    {
        if (this == Associated) onAssociated();
        else if (this == Dissociated) onDissociated();
        else otherwise(Value);
    }
}
