using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourcePolicy>))]
public sealed class XAmzTargetGetResourcePolicy : OpenStringEnum<XAmzTargetGetResourcePolicy>
{
    private XAmzTargetGetResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourcePolicy CloudTrail20131101GetResourcePolicy = new(
        "CloudTrail_20131101.GetResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetResourcePolicy => onCloudTrail20131101GetResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetResourcePolicy, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetResourcePolicy) onCloudTrail20131101GetResourcePolicy();
        else otherwise(Value);
    }
}
