using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailImportApi>))]
public sealed class XAmzTargetAwsCloudTrailImportApi : OpenStringEnum<XAmzTargetAwsCloudTrailImportApi>
{
    private XAmzTargetAwsCloudTrailImportApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailImportApi CloudTrail20131101GetImport = new(
        "CloudTrail_20131101.GetImport");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetImport, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetImport => onCloudTrail20131101GetImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetImport, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetImport) onCloudTrail20131101GetImport();
        else otherwise(Value);
    }
}
