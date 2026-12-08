using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEventConfiguration>))]
public sealed class XAmzTargetGetEventConfiguration : OpenStringEnum<XAmzTargetGetEventConfiguration>
{
    private XAmzTargetGetEventConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEventConfiguration CloudTrail20131101GetEventConfiguration = new(
        "CloudTrail_20131101.GetEventConfiguration");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetEventConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetEventConfiguration => onCloudTrail20131101GetEventConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetEventConfiguration, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetEventConfiguration) onCloudTrail20131101GetEventConfiguration();
        else otherwise(Value);
    }
}
