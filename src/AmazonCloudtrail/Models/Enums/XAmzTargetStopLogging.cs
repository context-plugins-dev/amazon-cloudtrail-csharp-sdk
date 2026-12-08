using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopLogging>))]
public sealed class XAmzTargetStopLogging : OpenStringEnum<XAmzTargetStopLogging>
{
    private XAmzTargetStopLogging(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopLogging CloudTrail20131101StopLogging = new("CloudTrail_20131101.StopLogging");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StopLogging, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StopLogging => onCloudTrail20131101StopLogging(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StopLogging, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StopLogging) onCloudTrail20131101StopLogging();
        else otherwise(Value);
    }
}
