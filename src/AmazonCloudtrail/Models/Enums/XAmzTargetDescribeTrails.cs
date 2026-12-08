using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTrails>))]
public sealed class XAmzTargetDescribeTrails : OpenStringEnum<XAmzTargetDescribeTrails>
{
    private XAmzTargetDescribeTrails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTrails CloudTrail20131101DescribeTrails = new(
        "CloudTrail_20131101.DescribeTrails");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DescribeTrails, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DescribeTrails => onCloudTrail20131101DescribeTrails(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DescribeTrails, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DescribeTrails) onCloudTrail20131101DescribeTrails();
        else otherwise(Value);
    }
}
