using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEventDataStore>))]
public sealed class XAmzTargetGetEventDataStore : OpenStringEnum<XAmzTargetGetEventDataStore>
{
    private XAmzTargetGetEventDataStore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEventDataStore CloudTrail20131101GetEventDataStore = new(
        "CloudTrail_20131101.GetEventDataStore");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101GetEventDataStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101GetEventDataStore => onCloudTrail20131101GetEventDataStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101GetEventDataStore, Action<string> otherwise)
    {
        if (this == CloudTrail20131101GetEventDataStore) onCloudTrail20131101GetEventDataStore();
        else otherwise(Value);
    }
}
