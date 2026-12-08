using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartDashboardRefresh>))]
public sealed class XAmzTargetStartDashboardRefresh : OpenStringEnum<XAmzTargetStartDashboardRefresh>
{
    private XAmzTargetStartDashboardRefresh(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartDashboardRefresh CloudTrail20131101StartDashboardRefresh = new(
        "CloudTrail_20131101.StartDashboardRefresh");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StartDashboardRefresh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StartDashboardRefresh => onCloudTrail20131101StartDashboardRefresh(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StartDashboardRefresh, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StartDashboardRefresh) onCloudTrail20131101StartDashboardRefresh();
        else otherwise(Value);
    }
}
