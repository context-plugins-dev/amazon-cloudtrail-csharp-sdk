using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The billing mode for the event data store.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BillingModeVariantFrcsmb>))]
public sealed class BillingModeVariantFrcsmb : OpenStringEnum<BillingModeVariantFrcsmb>
{
    private BillingModeVariantFrcsmb(string value) : base(value)
    {
    }

    public static readonly BillingModeVariantFrcsmb ExtendableRetentionPricing = new("EXTENDABLE_RETENTION_PRICING");

    public static readonly BillingModeVariantFrcsmb FixedRetentionPricing = new("FIXED_RETENTION_PRICING");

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
