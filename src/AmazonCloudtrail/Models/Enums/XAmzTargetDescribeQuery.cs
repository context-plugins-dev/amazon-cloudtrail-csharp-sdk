using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeQuery>))]
public sealed class XAmzTargetDescribeQuery : OpenStringEnum<XAmzTargetDescribeQuery>
{
    private XAmzTargetDescribeQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeQuery CloudTrail20131101DescribeQuery = new(
        "CloudTrail_20131101.DescribeQuery");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DescribeQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DescribeQuery => onCloudTrail20131101DescribeQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DescribeQuery, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DescribeQuery) onCloudTrail20131101DescribeQuery();
        else otherwise(Value);
    }
}
