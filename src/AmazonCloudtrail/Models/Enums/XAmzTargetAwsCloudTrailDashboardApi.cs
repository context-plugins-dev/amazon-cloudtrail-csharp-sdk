using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailDashboardApi>))]
public sealed class XAmzTargetAwsCloudTrailDashboardApi : OpenStringEnum<XAmzTargetAwsCloudTrailDashboardApi>
{
    private XAmzTargetAwsCloudTrailDashboardApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailDashboardApi CloudTrail20131101CreateDashboard = new(
        "CloudTrail_20131101.CreateDashboard");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101CreateDashboard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101CreateDashboard => onCloudTrail20131101CreateDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101CreateDashboard, Action<string> otherwise)
    {
        if (this == CloudTrail20131101CreateDashboard) onCloudTrail20131101CreateDashboard();
        else otherwise(Value);
    }
}
