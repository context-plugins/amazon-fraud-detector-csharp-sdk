using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The model type of the model version to delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelTypeDeleteModelVersionRequest>))]
public sealed class ModelTypeDeleteModelVersionRequest : OpenStringEnum<ModelTypeDeleteModelVersionRequest>
{
    private ModelTypeDeleteModelVersionRequest(string value) : base(value)
    {
    }

    public static readonly ModelTypeDeleteModelVersionRequest OnlineFraudInsights = new("ONLINE_FRAUD_INSIGHTS");

    public static readonly ModelTypeDeleteModelVersionRequest TransactionFraudInsights = new(
        "TRANSACTION_FRAUD_INSIGHTS");

    public static readonly ModelTypeDeleteModelVersionRequest AccountTakeoverInsights = new(
        "ACCOUNT_TAKEOVER_INSIGHTS");

    public TResult Match<TResult>(Func<TResult> onOnlineFraudInsights,
        Func<TResult> onTransactionFraudInsights,
        Func<TResult> onAccountTakeoverInsights,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnlineFraudInsights => onOnlineFraudInsights(),
            _ when this == TransactionFraudInsights => onTransactionFraudInsights(),
            _ when this == AccountTakeoverInsights => onAccountTakeoverInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnlineFraudInsights,
        Action onTransactionFraudInsights,
        Action onAccountTakeoverInsights,
        Action<string> otherwise)
    {
        if (this == OnlineFraudInsights) onOnlineFraudInsights();
        else if (this == TransactionFraudInsights) onTransactionFraudInsights();
        else if (this == AccountTakeoverInsights) onAccountTakeoverInsights();
        else otherwise(Value);
    }
}
