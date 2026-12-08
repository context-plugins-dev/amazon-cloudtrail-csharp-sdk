using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// You can't change the billing mode from EXTENDABLE_RETENTION_PRICING to FIXED_RETENTION_PRICING. If BillingMode is set to EXTENDABLE_RETENTION_PRICING and you want to use FIXED_RETENTION_PRICING instead, you'll need to stop ingestion on the event data store and create a new event data store that uses FIXED_RETENTION_PRICING. The billing mode for the event data store determines the cost for ingesting events and the default and maximum retention period for the event data store. The following are the possible values: EXTENDABLE_RETENTION_PRICING - This billing mode is generally recommended if you
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeUpdateEventDataStoreRequest>))]
public sealed class BillingModeUpdateEventDataStoreRequest : OpenStringEnum<BillingModeUpdateEventDataStoreRequest>
{
    private BillingModeUpdateEventDataStoreRequest(string value) : base(value)
    {
    }

    public static readonly BillingModeUpdateEventDataStoreRequest ExtendableRetentionPricing = new(
        "EXTENDABLE_RETENTION_PRICING");

    public static readonly BillingModeUpdateEventDataStoreRequest FixedRetentionPricing = new(
        "FIXED_RETENTION_PRICING");

    public TResult Match<TResult>(Func<TResult> onExtendableRetentionPricing,
        Func<TResult> onFixedRetentionPricing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExtendableRetentionPricing => onExtendableRetentionPricing(),
            _ when this == FixedRetentionPricing => onFixedRetentionPricing(),
            _ => otherwise(Value)
        };

    public void Match(Action onExtendableRetentionPricing, Action onFixedRetentionPricing, Action<string> otherwise)
    {
        if (this == ExtendableRetentionPricing) onExtendableRetentionPricing();
        else if (this == FixedRetentionPricing) onFixedRetentionPricing();
        else otherwise(Value);
    }
}
