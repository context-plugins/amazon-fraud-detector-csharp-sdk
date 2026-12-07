using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonFraudDetectorExternalModelApi>))]
public sealed class XAmzTargetAmazonFraudDetectorExternalModelApi : OpenStringEnum<XAmzTargetAmazonFraudDetectorExternalModelApi>
{
    private XAmzTargetAmazonFraudDetectorExternalModelApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonFraudDetectorExternalModelApi AwsHawksNestServiceFacadeDeleteExternalModel = new(
        "AWSHawksNestServiceFacade.DeleteExternalModel");

    public TResult Match<TResult>(Func<TResult> onAwsHawksNestServiceFacadeDeleteExternalModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHawksNestServiceFacadeDeleteExternalModel => onAwsHawksNestServiceFacadeDeleteExternalModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHawksNestServiceFacadeDeleteExternalModel, Action<string> otherwise)
    {
        if (this == AwsHawksNestServiceFacadeDeleteExternalModel) onAwsHawksNestServiceFacadeDeleteExternalModel();
        else otherwise(Value);
    }
}
