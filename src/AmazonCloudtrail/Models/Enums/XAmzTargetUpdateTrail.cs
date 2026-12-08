using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTrail>))]
public sealed class XAmzTargetUpdateTrail : OpenStringEnum<XAmzTargetUpdateTrail>
{
    private XAmzTargetUpdateTrail(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTrail CloudTrail20131101UpdateTrail = new("CloudTrail_20131101.UpdateTrail");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101UpdateTrail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101UpdateTrail => onCloudTrail20131101UpdateTrail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101UpdateTrail, Action<string> otherwise)
    {
        if (this == CloudTrail20131101UpdateTrail) onCloudTrail20131101UpdateTrail();
        else otherwise(Value);
    }
}
