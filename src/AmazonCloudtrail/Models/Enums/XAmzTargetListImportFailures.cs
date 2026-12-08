using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListImportFailures>))]
public sealed class XAmzTargetListImportFailures : OpenStringEnum<XAmzTargetListImportFailures>
{
    private XAmzTargetListImportFailures(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListImportFailures CloudTrail20131101ListImportFailures = new(
        "CloudTrail_20131101.ListImportFailures");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListImportFailures,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListImportFailures => onCloudTrail20131101ListImportFailures(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListImportFailures, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListImportFailures) onCloudTrail20131101ListImportFailures();
        else otherwise(Value);
    }
}
