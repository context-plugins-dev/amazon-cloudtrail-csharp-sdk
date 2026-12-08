using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSearchSampleQueries>))]
public sealed class XAmzTargetSearchSampleQueries : OpenStringEnum<XAmzTargetSearchSampleQueries>
{
    private XAmzTargetSearchSampleQueries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSearchSampleQueries CloudTrail20131101SearchSampleQueries = new(
        "CloudTrail_20131101.SearchSampleQueries");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101SearchSampleQueries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101SearchSampleQueries => onCloudTrail20131101SearchSampleQueries(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101SearchSampleQueries, Action<string> otherwise)
    {
        if (this == CloudTrail20131101SearchSampleQueries) onCloudTrail20131101SearchSampleQueries();
        else otherwise(Value);
    }
}
