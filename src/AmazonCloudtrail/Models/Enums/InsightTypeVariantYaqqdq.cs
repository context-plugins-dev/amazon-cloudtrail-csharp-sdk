using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The type of CloudTrail Insights event, which is either ApiCallRateInsight or ApiErrorRateInsight. The ApiCallRateInsight Insights type analyzes write-only management API calls that are aggregated per minute against a baseline API call volume. The ApiErrorRateInsight Insights type analyzes management API calls that result in error codes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InsightTypeVariantYaqqdq>))]
public sealed class InsightTypeVariantYaqqdq : OpenStringEnum<InsightTypeVariantYaqqdq>
{
    private InsightTypeVariantYaqqdq(string value) : base(value)
    {
    }

    public static readonly InsightTypeVariantYaqqdq ApiCallRateInsight = new("ApiCallRateInsight");

    public static readonly InsightTypeVariantYaqqdq ApiErrorRateInsight = new("ApiErrorRateInsight");

    public TResult Match<TResult>(Func<TResult> onApiCallRateInsight,
        Func<TResult> onApiErrorRateInsight,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApiCallRateInsight => onApiCallRateInsight(),
            _ when this == ApiErrorRateInsight => onApiErrorRateInsight(),
            _ => otherwise(Value)
        };

    public void Match(Action onApiCallRateInsight, Action onApiErrorRateInsight, Action<string> otherwise)
    {
        if (this == ApiCallRateInsight) onApiCallRateInsight();
        else if (this == ApiErrorRateInsight) onApiErrorRateInsight();
        else otherwise(Value);
    }
}
