using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopEventDataStoreIngestion>))]
public sealed class XAmzTargetStopEventDataStoreIngestion : OpenStringEnum<XAmzTargetStopEventDataStoreIngestion>
{
    private XAmzTargetStopEventDataStoreIngestion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopEventDataStoreIngestion CloudTrail20131101StopEventDataStoreIngestion = new(
        "CloudTrail_20131101.StopEventDataStoreIngestion");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StopEventDataStoreIngestion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CloudTrail20131101StopEventDataStoreIngestion => onCloudTrail20131101StopEventDataStoreIngestion(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StopEventDataStoreIngestion, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StopEventDataStoreIngestion) onCloudTrail20131101StopEventDataStoreIngestion();
        else otherwise(Value);
    }
}
