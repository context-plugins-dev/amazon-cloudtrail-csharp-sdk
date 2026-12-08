using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutInsightSelectors>))]
public sealed class XAmzTargetPutInsightSelectors : OpenStringEnum<XAmzTargetPutInsightSelectors>
{
    private XAmzTargetPutInsightSelectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutInsightSelectors CloudTrail20131101PutInsightSelectors = new(
        "CloudTrail_20131101.PutInsightSelectors");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101PutInsightSelectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101PutInsightSelectors => onCloudTrail20131101PutInsightSelectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101PutInsightSelectors, Action<string> otherwise)
    {
        if (this == CloudTrail20131101PutInsightSelectors) onCloudTrail20131101PutInsightSelectors();
        else otherwise(Value);
    }
}
