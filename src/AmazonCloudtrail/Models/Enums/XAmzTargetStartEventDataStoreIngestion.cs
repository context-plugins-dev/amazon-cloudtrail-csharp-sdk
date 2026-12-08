using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartEventDataStoreIngestion>))]
public sealed class XAmzTargetStartEventDataStoreIngestion : OpenStringEnum<XAmzTargetStartEventDataStoreIngestion>
{
    private XAmzTargetStartEventDataStoreIngestion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartEventDataStoreIngestion CloudTrail20131101StartEventDataStoreIngestion = new(
        "CloudTrail_20131101.StartEventDataStoreIngestion");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101StartEventDataStoreIngestion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CloudTrail20131101StartEventDataStoreIngestion => onCloudTrail20131101StartEventDataStoreIngestion(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101StartEventDataStoreIngestion, Action<string> otherwise)
    {
        if (this == CloudTrail20131101StartEventDataStoreIngestion) onCloudTrail20131101StartEventDataStoreIngestion();
        else otherwise(Value);
    }
}
