using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEventDataStore>))]
public sealed class XAmzTargetUpdateEventDataStore : OpenStringEnum<XAmzTargetUpdateEventDataStore>
{
    private XAmzTargetUpdateEventDataStore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEventDataStore CloudTrail20131101UpdateEventDataStore = new(
        "CloudTrail_20131101.UpdateEventDataStore");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101UpdateEventDataStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101UpdateEventDataStore => onCloudTrail20131101UpdateEventDataStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101UpdateEventDataStore, Action<string> otherwise)
    {
        if (this == CloudTrail20131101UpdateEventDataStore) onCloudTrail20131101UpdateEventDataStore();
        else otherwise(Value);
    }
}
