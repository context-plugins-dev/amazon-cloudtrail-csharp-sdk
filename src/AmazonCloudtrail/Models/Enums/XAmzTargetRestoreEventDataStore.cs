using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRestoreEventDataStore>))]
public sealed class XAmzTargetRestoreEventDataStore : OpenStringEnum<XAmzTargetRestoreEventDataStore>
{
    private XAmzTargetRestoreEventDataStore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRestoreEventDataStore CloudTrail20131101RestoreEventDataStore = new(
        "CloudTrail_20131101.RestoreEventDataStore");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101RestoreEventDataStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101RestoreEventDataStore => onCloudTrail20131101RestoreEventDataStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101RestoreEventDataStore, Action<string> otherwise)
    {
        if (this == CloudTrail20131101RestoreEventDataStore) onCloudTrail20131101RestoreEventDataStore();
        else otherwise(Value);
    }
}
