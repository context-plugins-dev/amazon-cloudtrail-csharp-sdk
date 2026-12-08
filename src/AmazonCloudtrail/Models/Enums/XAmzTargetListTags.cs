using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTags>))]
public sealed class XAmzTargetListTags : OpenStringEnum<XAmzTargetListTags>
{
    private XAmzTargetListTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTags CloudTrail20131101ListTags = new("CloudTrail_20131101.ListTags");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListTags => onCloudTrail20131101ListTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListTags, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListTags) onCloudTrail20131101ListTags();
        else otherwise(Value);
    }
}
