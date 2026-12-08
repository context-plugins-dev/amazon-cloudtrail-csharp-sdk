using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The billing mode for the event data store determines the cost for ingesting events and the default and maximum retention period for the event data store. The following are the possible values: EXTENDABLE_RETENTION_PRICING - This billing mode is generally recommended if you want a flexible retention period of up to 3653 days (about 10 years). The default retention period for this billing mode is 366 days. FIXED_RETENTION_PRICING - This billing mode is recommended if you expect to ingest more than 25 TB of event data per month and need a retention period of up to 2557 days (about 7 years). The d
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingMode>))]
public sealed class BillingMode : OpenStringEnum<BillingMode>
{
    private BillingMode(string value) : base(value)
    {
    }

    public static readonly BillingMode ExtendableRetentionPricing = new("EXTENDABLE_RETENTION_PRICING");

    public static readonly BillingMode FixedRetentionPricing = new("FIXED_RETENTION_PRICING");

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
