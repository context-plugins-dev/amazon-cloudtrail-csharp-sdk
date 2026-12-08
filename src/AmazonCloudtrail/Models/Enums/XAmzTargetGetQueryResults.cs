using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetQueryResults>))]
public sealed class XAmzTargetGetQueryResults : OpenStringEnum<XAmzTargetGetQueryResults>
{
    private XAmzTargetGetQueryResults(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetQueryResults CloudTrail20131101GetQueryResults = new(
        "CloudTrail_20131101.GetQueryResults");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetQueryResults, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetQueryResults => onCloudTrail20131101GetQueryResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetQueryResults, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetQueryResults) onCloudTrail20131101GetQueryResults();
        else otherwise(Value);
    }
}
