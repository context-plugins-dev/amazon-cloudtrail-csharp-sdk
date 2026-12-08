using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartImport>))]
public sealed class XAmzTargetStartImport : OpenStringEnum<XAmzTargetStartImport>
{
    private XAmzTargetStartImport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartImport CloudTrail20131101StartImport = new("CloudTrail_20131101.StartImport");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StartImport, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StartImport => onCloudTrail20131101StartImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StartImport, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StartImport) onCloudTrail20131101StartImport();
        else otherwise(Value);
    }
}
