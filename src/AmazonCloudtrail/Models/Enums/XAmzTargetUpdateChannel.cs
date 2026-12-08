using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateChannel>))]
public sealed class XAmzTargetUpdateChannel : OpenStringEnum<XAmzTargetUpdateChannel>
{
    private XAmzTargetUpdateChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateChannel CloudTrail20131101UpdateChannel = new(
        "CloudTrail_20131101.UpdateChannel");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101UpdateChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101UpdateChannel => onCloudTrail20131101UpdateChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101UpdateChannel, Action<string> otherwise)
    {
        if (this == CloudTrail20131101UpdateChannel) onCloudTrail20131101UpdateChannel();
        else otherwise(Value);
    }
}
