using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInsightsData>))]
public sealed class XAmzTargetListInsightsData : OpenStringEnum<XAmzTargetListInsightsData>
{
    private XAmzTargetListInsightsData(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInsightsData CloudTrail20131101ListInsightsData = new(
        "CloudTrail_20131101.ListInsightsData");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListInsightsData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListInsightsData => onCloudTrail20131101ListInsightsData(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListInsightsData, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListInsightsData) onCloudTrail20131101ListInsightsData();
        else otherwise(Value);
    }
}
