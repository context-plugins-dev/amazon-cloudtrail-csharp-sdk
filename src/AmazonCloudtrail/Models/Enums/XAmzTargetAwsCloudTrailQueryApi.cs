using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailQueryApi>))]
public sealed class XAmzTargetAwsCloudTrailQueryApi : OpenStringEnum<XAmzTargetAwsCloudTrailQueryApi>
{
    private XAmzTargetAwsCloudTrailQueryApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailQueryApi CloudTrail20131101CancelQuery = new(
        "CloudTrail_20131101.CancelQuery");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101CancelQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101CancelQuery => onCloudTrail20131101CancelQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101CancelQuery, Action<string> otherwise)
    {
        if (this == CloudTrail20131101CancelQuery) onCloudTrail20131101CancelQuery();
        else otherwise(Value);
    }
}
