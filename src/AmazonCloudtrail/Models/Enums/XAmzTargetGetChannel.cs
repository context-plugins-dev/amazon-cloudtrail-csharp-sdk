using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetChannel>))]
public sealed class XAmzTargetGetChannel : OpenStringEnum<XAmzTargetGetChannel>
{
    private XAmzTargetGetChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetChannel CloudTrail20131101GetChannel = new("CloudTrail_20131101.GetChannel");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetChannel => onCloudTrail20131101GetChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetChannel, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetChannel) onCloudTrail20131101GetChannel();
        else otherwise(Value);
    }
}
