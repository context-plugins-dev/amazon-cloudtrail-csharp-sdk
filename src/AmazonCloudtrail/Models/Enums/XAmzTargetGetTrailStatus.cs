using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTrailStatus>))]
public sealed class XAmzTargetGetTrailStatus : OpenStringEnum<XAmzTargetGetTrailStatus>
{
    private XAmzTargetGetTrailStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTrailStatus CloudTrail20131101GetTrailStatus = new(
        "CloudTrail_20131101.GetTrailStatus");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetTrailStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetTrailStatus => onCloudTrail20131101GetTrailStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetTrailStatus, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetTrailStatus) onCloudTrail20131101GetTrailStatus();
        else otherwise(Value);
    }
}
