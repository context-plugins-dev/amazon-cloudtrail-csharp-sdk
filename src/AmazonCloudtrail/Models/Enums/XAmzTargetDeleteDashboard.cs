using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDashboard>))]
public sealed class XAmzTargetDeleteDashboard : OpenStringEnum<XAmzTargetDeleteDashboard>
{
    private XAmzTargetDeleteDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDashboard CloudTrail20131101DeleteDashboard = new(
        "CloudTrail_20131101.DeleteDashboard");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeleteDashboard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DeleteDashboard => onCloudTrail20131101DeleteDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeleteDashboard, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DeleteDashboard) onCloudTrail20131101DeleteDashboard();
        else otherwise(Value);
    }
}
