using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteChannel>))]
public sealed class XAmzTargetDeleteChannel : OpenStringEnum<XAmzTargetDeleteChannel>
{
    private XAmzTargetDeleteChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteChannel CloudTrail20131101DeleteChannel = new(
        "CloudTrail_20131101.DeleteChannel");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeleteChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DeleteChannel => onCloudTrail20131101DeleteChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeleteChannel, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DeleteChannel) onCloudTrail20131101DeleteChannel();
        else otherwise(Value);
    }
}
