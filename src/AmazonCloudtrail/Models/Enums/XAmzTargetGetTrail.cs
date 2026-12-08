using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTrail>))]
public sealed class XAmzTargetGetTrail : OpenStringEnum<XAmzTargetGetTrail>
{
    private XAmzTargetGetTrail(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTrail CloudTrail20131101GetTrail = new("CloudTrail_20131101.GetTrail");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetTrail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetTrail => onCloudTrail20131101GetTrail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetTrail, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetTrail) onCloudTrail20131101GetTrail();
        else otherwise(Value);
    }
}
