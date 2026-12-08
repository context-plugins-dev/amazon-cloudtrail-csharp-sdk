using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEventSelectors>))]
public sealed class XAmzTargetGetEventSelectors : OpenStringEnum<XAmzTargetGetEventSelectors>
{
    private XAmzTargetGetEventSelectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEventSelectors CloudTrail20131101GetEventSelectors = new(
        "CloudTrail_20131101.GetEventSelectors");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetEventSelectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetEventSelectors => onCloudTrail20131101GetEventSelectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetEventSelectors, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetEventSelectors) onCloudTrail20131101GetEventSelectors();
        else otherwise(Value);
    }
}
