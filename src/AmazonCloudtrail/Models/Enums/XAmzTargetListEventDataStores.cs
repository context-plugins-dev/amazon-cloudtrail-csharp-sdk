using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEventDataStores>))]
public sealed class XAmzTargetListEventDataStores : OpenStringEnum<XAmzTargetListEventDataStores>
{
    private XAmzTargetListEventDataStores(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEventDataStores CloudTrail20131101ListEventDataStores = new(
        "CloudTrail_20131101.ListEventDataStores");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101ListEventDataStores,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101ListEventDataStores => onCloudTrail20131101ListEventDataStores(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101ListEventDataStores, Action<string> otherwise)
    {
        if (this == CloudTrail20131101ListEventDataStores) onCloudTrail20131101ListEventDataStores();
        else otherwise(Value);
    }
}
