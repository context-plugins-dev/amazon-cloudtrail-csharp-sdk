using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListImports>))]
public sealed class XAmzTargetListImports : OpenStringEnum<XAmzTargetListImports>
{
    private XAmzTargetListImports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListImports CloudTrail20131101ListImports = new("CloudTrail_20131101.ListImports");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListImports, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListImports => onCloudTrail20131101ListImports(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListImports, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListImports) onCloudTrail20131101ListImports();
        else otherwise(Value);
    }
}
