using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailEventDataStoresApi>))]
public sealed class XAmzTargetAwsCloudTrailEventDataStoresApi : OpenStringEnum<XAmzTargetAwsCloudTrailEventDataStoresApi>
{
    private XAmzTargetAwsCloudTrailEventDataStoresApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailEventDataStoresApi CloudTrail20131101CreateEventDataStore = new(
        "CloudTrail_20131101.CreateEventDataStore");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101CreateEventDataStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101CreateEventDataStore => onCloudTrail20131101CreateEventDataStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101CreateEventDataStore, Action<string> otherwise)
    {
        if (this == CloudTrail20131101CreateEventDataStore) onCloudTrail20131101CreateEventDataStore();
        else otherwise(Value);
    }
}
