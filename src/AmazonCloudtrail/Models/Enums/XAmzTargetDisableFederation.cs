using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableFederation>))]
public sealed class XAmzTargetDisableFederation : OpenStringEnum<XAmzTargetDisableFederation>
{
    private XAmzTargetDisableFederation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableFederation CloudTrail20131101DisableFederation = new(
        "CloudTrail_20131101.DisableFederation");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DisableFederation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DisableFederation => onCloudTrail20131101DisableFederation(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DisableFederation, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DisableFederation) onCloudTrail20131101DisableFederation();
        else otherwise(Value);
    }
}
