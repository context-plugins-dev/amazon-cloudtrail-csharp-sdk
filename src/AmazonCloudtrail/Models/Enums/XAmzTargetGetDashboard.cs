using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDashboard>))]
public sealed class XAmzTargetGetDashboard : OpenStringEnum<XAmzTargetGetDashboard>
{
    private XAmzTargetGetDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDashboard CloudTrail20131101GetDashboard = new(
        "CloudTrail_20131101.GetDashboard");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetDashboard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetDashboard => onCloudTrail20131101GetDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetDashboard, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetDashboard) onCloudTrail20131101GetDashboard();
        else otherwise(Value);
    }
}
