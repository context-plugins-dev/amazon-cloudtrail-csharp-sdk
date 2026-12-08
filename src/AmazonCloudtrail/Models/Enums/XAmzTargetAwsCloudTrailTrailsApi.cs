using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailTrailsApi>))]
public sealed class XAmzTargetAwsCloudTrailTrailsApi : OpenStringEnum<XAmzTargetAwsCloudTrailTrailsApi>
{
    private XAmzTargetAwsCloudTrailTrailsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailTrailsApi CloudTrail20131101CreateTrail = new(
        "CloudTrail_20131101.CreateTrail");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101CreateTrail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101CreateTrail => onCloudTrail20131101CreateTrail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101CreateTrail, Action<string> otherwise)
    {
        if (this == CloudTrail20131101CreateTrail) onCloudTrail20131101CreateTrail();
        else otherwise(Value);
    }
}
