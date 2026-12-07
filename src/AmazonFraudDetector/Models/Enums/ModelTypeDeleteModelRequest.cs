using System;
using System.Text.Json.Serialization;
using AmazonFraudDetector.Core.Enum;

namespace AmazonFraudDetector.Models.Enums;

/// <summary>
/// The model type of the model to delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelTypeDeleteModelRequest>))]
public sealed class ModelTypeDeleteModelRequest : OpenStringEnum<ModelTypeDeleteModelRequest>
{
    private ModelTypeDeleteModelRequest(string value) : base(value)
    {
    }

    public static readonly ModelTypeDeleteModelRequest OnlineFraudInsights = new("ONLINE_FRAUD_INSIGHTS");

    public static readonly ModelTypeDeleteModelRequest TransactionFraudInsights = new("TRANSACTION_FRAUD_INSIGHTS");

    public static readonly ModelTypeDeleteModelRequest AccountTakeoverInsights = new("ACCOUNT_TAKEOVER_INSIGHTS");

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
