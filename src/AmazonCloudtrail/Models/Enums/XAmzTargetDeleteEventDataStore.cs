using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEventDataStore>))]
public sealed class XAmzTargetDeleteEventDataStore : OpenStringEnum<XAmzTargetDeleteEventDataStore>
{
    private XAmzTargetDeleteEventDataStore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEventDataStore CloudTrail20131101DeleteEventDataStore = new(
        "CloudTrail_20131101.DeleteEventDataStore");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeleteEventDataStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101DeleteEventDataStore => onCloudTrail20131101DeleteEventDataStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeleteEventDataStore, Action<string> otherwise)
    {
        if (this == CloudTrail20131101DeleteEventDataStore) onCloudTrail20131101DeleteEventDataStore();
        else otherwise(Value);
    }
}
