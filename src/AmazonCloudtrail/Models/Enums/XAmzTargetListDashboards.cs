using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDashboards>))]
public sealed class XAmzTargetListDashboards : OpenStringEnum<XAmzTargetListDashboards>
{
    private XAmzTargetListDashboards(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDashboards CloudTrail20131101ListDashboards = new(
        "CloudTrail_20131101.ListDashboards");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListDashboards, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListDashboards => onCloudTrail20131101ListDashboards(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListDashboards, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListDashboards) onCloudTrail20131101ListDashboards();
        else otherwise(Value);
    }
}
