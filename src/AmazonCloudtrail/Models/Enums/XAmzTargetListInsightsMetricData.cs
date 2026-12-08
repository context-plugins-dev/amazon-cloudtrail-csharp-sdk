using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInsightsMetricData>))]
public sealed class XAmzTargetListInsightsMetricData : OpenStringEnum<XAmzTargetListInsightsMetricData>
{
    private XAmzTargetListInsightsMetricData(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInsightsMetricData CloudTrail20131101ListInsightsMetricData = new(
        "CloudTrail_20131101.ListInsightsMetricData");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListInsightsMetricData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListInsightsMetricData => onCloudTrail20131101ListInsightsMetricData(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListInsightsMetricData, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListInsightsMetricData) onCloudTrail20131101ListInsightsMetricData();
        else otherwise(Value);
    }
}
