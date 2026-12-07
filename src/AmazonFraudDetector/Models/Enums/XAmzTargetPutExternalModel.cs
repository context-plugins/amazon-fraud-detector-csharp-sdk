using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutExternalModel>))]
public sealed class XAmzTargetPutExternalModel : OpenStringEnum<XAmzTargetPutExternalModel>
{
    private XAmzTargetPutExternalModel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutExternalModel AwsHawksNestServiceFacadePutExternalModel = new(
        "AWSHawksNestServiceFacade.PutExternalModel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadePutExternalModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHawksNestServiceFacadePutExternalModel => onAwsHawksNestServiceFacadePutExternalModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadePutExternalModel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadePutExternalModel) onAwsHawksNestServiceFacadePutExternalModel();
        else otherwise(Value);
    }
}
