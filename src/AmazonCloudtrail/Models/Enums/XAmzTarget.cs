using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget CloudTrail20131101CreateChannel = new("CloudTrail_20131101.CreateChannel");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101CreateChannel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101CreateChannel => onCloudTrail20131101CreateChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101CreateChannel, Action<string> otherwise)
    {
        if (this == CloudTrail20131101CreateChannel) onCloudTrail20131101CreateChannel();
        else otherwise(Value);
    }
}
