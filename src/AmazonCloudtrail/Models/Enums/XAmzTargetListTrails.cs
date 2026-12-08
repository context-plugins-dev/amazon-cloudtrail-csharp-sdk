using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTrails>))]
public sealed class XAmzTargetListTrails : OpenStringEnum<XAmzTargetListTrails>
{
    private XAmzTargetListTrails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTrails CloudTrail20131101ListTrails = new("CloudTrail_20131101.ListTrails");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListTrails, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListTrails => onCloudTrail20131101ListTrails(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListTrails, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListTrails) onCloudTrail20131101ListTrails();
        else otherwise(Value);
    }
}
