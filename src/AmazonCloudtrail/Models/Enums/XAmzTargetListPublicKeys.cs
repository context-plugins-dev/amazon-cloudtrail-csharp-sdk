using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPublicKeys>))]
public sealed class XAmzTargetListPublicKeys : OpenStringEnum<XAmzTargetListPublicKeys>
{
    private XAmzTargetListPublicKeys(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPublicKeys CloudTrail20131101ListPublicKeys = new(
        "CloudTrail_20131101.ListPublicKeys");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListPublicKeys, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListPublicKeys => onCloudTrail20131101ListPublicKeys(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListPublicKeys, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListPublicKeys) onCloudTrail20131101ListPublicKeys();
        else otherwise(Value);
    }
}
