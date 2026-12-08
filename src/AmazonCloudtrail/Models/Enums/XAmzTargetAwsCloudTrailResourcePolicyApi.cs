using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailResourcePolicyApi>))]
public sealed class XAmzTargetAwsCloudTrailResourcePolicyApi : OpenStringEnum<XAmzTargetAwsCloudTrailResourcePolicyApi>
{
    private XAmzTargetAwsCloudTrailResourcePolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailResourcePolicyApi CloudTrail20131101DeleteResourcePolicy = new(
        "CloudTrail_20131101.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeleteResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DeleteResourcePolicy => onCloudTrail20131101DeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DeleteResourcePolicy) onCloudTrail20131101DeleteResourcePolicy();
        else otherwise(Value);
    }
}
