using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The type of Insights events to log on a trail or event data store. ApiCallRateInsight and ApiErrorRateInsight are valid Insight types. The ApiCallRateInsight Insights type analyzes write-only management API calls or read and write data API calls that are aggregated per minute against a baseline API call volume. The ApiErrorRateInsight Insights type analyzes management and data API calls that result in error codes. The error is shown if the API call is unsuccessful.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InsightType>))]
public sealed class InsightType : OpenStringEnum<InsightType>
{
    private InsightType(string value) : base(value)
    {
    }

    public static readonly InsightType ApiCallRateInsight = new("ApiCallRateInsight");

    public static readonly InsightType ApiErrorRateInsight = new("ApiErrorRateInsight");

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
