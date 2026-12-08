using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutEventConfiguration>))]
public sealed class XAmzTargetPutEventConfiguration : OpenStringEnum<XAmzTargetPutEventConfiguration>
{
    private XAmzTargetPutEventConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutEventConfiguration CloudTrail20131101PutEventConfiguration = new(
        "CloudTrail_20131101.PutEventConfiguration");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101PutEventConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101PutEventConfiguration => onCloudTrail20131101PutEventConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101PutEventConfiguration, Action<string> otherwise)
    {
        if (this == CloudTrail20131101PutEventConfiguration) onCloudTrail20131101PutEventConfiguration();
        else otherwise(Value);
    }
}
