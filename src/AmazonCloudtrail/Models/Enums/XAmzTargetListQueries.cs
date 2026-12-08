using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListQueries>))]
public sealed class XAmzTargetListQueries : OpenStringEnum<XAmzTargetListQueries>
{
    private XAmzTargetListQueries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListQueries CloudTrail20131101ListQueries = new("CloudTrail_20131101.ListQueries");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListQueries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListQueries => onCloudTrail20131101ListQueries(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListQueries, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListQueries) onCloudTrail20131101ListQueries();
        else otherwise(Value);
    }
}
