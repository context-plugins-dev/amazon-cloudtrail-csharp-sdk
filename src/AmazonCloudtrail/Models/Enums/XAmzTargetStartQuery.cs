using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartQuery>))]
public sealed class XAmzTargetStartQuery : OpenStringEnum<XAmzTargetStartQuery>
{
    private XAmzTargetStartQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartQuery CloudTrail20131101StartQuery = new("CloudTrail_20131101.StartQuery");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StartQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101StartQuery => onCloudTrail20131101StartQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StartQuery, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StartQuery) onCloudTrail20131101StartQuery();
        else otherwise(Value);
    }
}
