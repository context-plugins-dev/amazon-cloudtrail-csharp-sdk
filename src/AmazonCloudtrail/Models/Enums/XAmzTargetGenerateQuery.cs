using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGenerateQuery>))]
public sealed class XAmzTargetGenerateQuery : OpenStringEnum<XAmzTargetGenerateQuery>
{
    private XAmzTargetGenerateQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGenerateQuery CloudTrail20131101GenerateQuery = new(
        "CloudTrail_20131101.GenerateQuery");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GenerateQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GenerateQuery => onCloudTrail20131101GenerateQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GenerateQuery, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GenerateQuery) onCloudTrail20131101GenerateQuery();
        else otherwise(Value);
    }
}
