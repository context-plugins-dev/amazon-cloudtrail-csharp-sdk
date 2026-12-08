using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableFederation>))]
public sealed class XAmzTargetEnableFederation : OpenStringEnum<XAmzTargetEnableFederation>
{
    private XAmzTargetEnableFederation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableFederation CloudTrail20131101EnableFederation = new(
        "CloudTrail_20131101.EnableFederation");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101EnableFederation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101EnableFederation => onCloudTrail20131101EnableFederation(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101EnableFederation, Action<string> otherwise)
    {
        if (this == CloudTrail20131101EnableFederation) onCloudTrail20131101EnableFederation();
        else otherwise(Value);
    }
}
