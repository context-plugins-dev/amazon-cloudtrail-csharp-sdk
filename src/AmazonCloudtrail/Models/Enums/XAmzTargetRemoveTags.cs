using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTags>))]
public sealed class XAmzTargetRemoveTags : OpenStringEnum<XAmzTargetRemoveTags>
{
    private XAmzTargetRemoveTags(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTags CloudTrail20131101RemoveTags = new("CloudTrail_20131101.RemoveTags");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101RemoveTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101RemoveTags => onCloudTrail20131101RemoveTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101RemoveTags, Action<string> otherwise)
    {
        if (this == CloudTrail20131101RemoveTags) onCloudTrail20131101RemoveTags();
        else otherwise(Value);
    }
}
