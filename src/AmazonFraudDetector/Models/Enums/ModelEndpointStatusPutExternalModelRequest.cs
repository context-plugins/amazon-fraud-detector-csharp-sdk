using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The model endpoint’s status in Amazon Fraud Detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelEndpointStatusPutExternalModelRequest>))]
public sealed class ModelEndpointStatusPutExternalModelRequest : OpenStringEnum<ModelEndpointStatusPutExternalModelRequest>
{
    private ModelEndpointStatusPutExternalModelRequest(string value) : base(value)
    {
    }

    public static readonly ModelEndpointStatusPutExternalModelRequest Associated = new("ASSOCIATED");

    public static readonly ModelEndpointStatusPutExternalModelRequest Dissociated = new("DISSOCIATED");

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
