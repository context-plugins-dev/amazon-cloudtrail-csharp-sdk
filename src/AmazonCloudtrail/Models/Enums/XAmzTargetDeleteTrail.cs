using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTrail>))]
public sealed class XAmzTargetDeleteTrail : OpenStringEnum<XAmzTargetDeleteTrail>
{
    private XAmzTargetDeleteTrail(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTrail CloudTrail20131101DeleteTrail = new("CloudTrail_20131101.DeleteTrail");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeleteTrail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DeleteTrail => onCloudTrail20131101DeleteTrail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeleteTrail, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DeleteTrail) onCloudTrail20131101DeleteTrail();
        else otherwise(Value);
    }
}
