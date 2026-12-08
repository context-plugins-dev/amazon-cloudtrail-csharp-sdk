using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDashboard>))]
public sealed class XAmzTargetUpdateDashboard : OpenStringEnum<XAmzTargetUpdateDashboard>
{
    private XAmzTargetUpdateDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDashboard CloudTrail20131101UpdateDashboard = new(
        "CloudTrail_20131101.UpdateDashboard");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101UpdateDashboard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101UpdateDashboard => onCloudTrail20131101UpdateDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101UpdateDashboard, Action<string> otherwise)
    {
        if (this == CloudTrail20131101UpdateDashboard) onCloudTrail20131101UpdateDashboard();
        else otherwise(Value);
    }
}
