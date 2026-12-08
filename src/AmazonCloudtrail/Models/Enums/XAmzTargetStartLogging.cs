using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartLogging>))]
public sealed class XAmzTargetStartLogging : OpenStringEnum<XAmzTargetStartLogging>
{
    private XAmzTargetStartLogging(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartLogging CloudTrail20131101StartLogging = new(
        "CloudTrail_20131101.StartLogging");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StartLogging, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StartLogging => onCloudTrail20131101StartLogging(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StartLogging, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StartLogging) onCloudTrail20131101StartLogging();
        else otherwise(Value);
    }
}
