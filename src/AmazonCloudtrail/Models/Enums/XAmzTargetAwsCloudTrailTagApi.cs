using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailTagApi>))]
public sealed class XAmzTargetAwsCloudTrailTagApi : OpenStringEnum<XAmzTargetAwsCloudTrailTagApi>
{
    private XAmzTargetAwsCloudTrailTagApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailTagApi CloudTrail20131101AddTags = new("CloudTrail_20131101.AddTags");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101AddTags, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101AddTags => onCloudTrail20131101AddTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101AddTags, Action<string> otherwise)
    {
        if (this == CloudTrail20131101AddTags) onCloudTrail20131101AddTags();
        else otherwise(Value);
    }
}
