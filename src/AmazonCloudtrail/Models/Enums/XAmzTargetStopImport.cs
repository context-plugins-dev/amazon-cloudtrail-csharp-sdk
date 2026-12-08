using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopImport>))]
public sealed class XAmzTargetStopImport : OpenStringEnum<XAmzTargetStopImport>
{
    private XAmzTargetStopImport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopImport CloudTrail20131101StopImport = new("CloudTrail_20131101.StopImport");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StopImport, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StopImport => onCloudTrail20131101StopImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StopImport, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StopImport) onCloudTrail20131101StopImport();
        else otherwise(Value);
    }
}
