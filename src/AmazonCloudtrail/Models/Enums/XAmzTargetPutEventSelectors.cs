using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutEventSelectors>))]
public sealed class XAmzTargetPutEventSelectors : OpenStringEnum<XAmzTargetPutEventSelectors>
{
    private XAmzTargetPutEventSelectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutEventSelectors CloudTrail20131101PutEventSelectors = new(
        "CloudTrail_20131101.PutEventSelectors");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101PutEventSelectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101PutEventSelectors => onCloudTrail20131101PutEventSelectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101PutEventSelectors, Action<string> otherwise)
    {
        if (this == CloudTrail20131101PutEventSelectors) onCloudTrail20131101PutEventSelectors();
        else otherwise(Value);
    }
}
