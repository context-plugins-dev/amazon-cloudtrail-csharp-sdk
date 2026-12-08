using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetInsightSelectors>))]
public sealed class XAmzTargetGetInsightSelectors : OpenStringEnum<XAmzTargetGetInsightSelectors>
{
    private XAmzTargetGetInsightSelectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetInsightSelectors CloudTrail20131101GetInsightSelectors = new(
        "CloudTrail_20131101.GetInsightSelectors");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetInsightSelectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetInsightSelectors => onCloudTrail20131101GetInsightSelectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetInsightSelectors, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetInsightSelectors) onCloudTrail20131101GetInsightSelectors();
        else otherwise(Value);
    }
}
