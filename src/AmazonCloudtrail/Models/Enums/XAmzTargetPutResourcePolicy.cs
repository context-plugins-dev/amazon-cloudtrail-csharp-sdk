using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourcePolicy>))]
public sealed class XAmzTargetPutResourcePolicy : OpenStringEnum<XAmzTargetPutResourcePolicy>
{
    private XAmzTargetPutResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourcePolicy CloudTrail20131101PutResourcePolicy = new(
        "CloudTrail_20131101.PutResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101PutResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101PutResourcePolicy => onCloudTrail20131101PutResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101PutResourcePolicy, Action<string> otherwise)
    {
        if (this == CloudTrail20131101PutResourcePolicy) onCloudTrail20131101PutResourcePolicy();
        else otherwise(Value);
    }
}
