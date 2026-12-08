using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListChannels>))]
public sealed class XAmzTargetListChannels : OpenStringEnum<XAmzTargetListChannels>
{
    private XAmzTargetListChannels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListChannels CloudTrail20131101ListChannels = new(
        "CloudTrail_20131101.ListChannels");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListChannels, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListChannels => onCloudTrail20131101ListChannels(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListChannels, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListChannels) onCloudTrail20131101ListChannels();
        else otherwise(Value);
    }
}
