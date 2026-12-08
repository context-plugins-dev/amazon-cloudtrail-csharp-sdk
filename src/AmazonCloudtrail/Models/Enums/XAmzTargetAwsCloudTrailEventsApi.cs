using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCloudTrailEventsApi>))]
public sealed class XAmzTargetAwsCloudTrailEventsApi : OpenStringEnum<XAmzTargetAwsCloudTrailEventsApi>
{
    private XAmzTargetAwsCloudTrailEventsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCloudTrailEventsApi CloudTrail20131101LookupEvents = new(
        "CloudTrail_20131101.LookupEvents");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101LookupEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail20131101LookupEvents => onCloudTrail20131101LookupEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101LookupEvents, Action<string> otherwise)
    {
        if (this == CloudTrail20131101LookupEvents) onCloudTrail20131101LookupEvents();
        else otherwise(Value);
    }
}
