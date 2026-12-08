using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventCategoryAwsCloudTrailOperationsApi>))]
public sealed class EventCategoryAwsCloudTrailOperationsApi : OpenStringEnum<EventCategoryAwsCloudTrailOperationsApi>
{
    private EventCategoryAwsCloudTrailOperationsApi(string value) : base(value)
    {
    }

    public static readonly EventCategoryAwsCloudTrailOperationsApi Management = new("Management");

    public static readonly EventCategoryAwsCloudTrailOperationsApi Data = new("Data");

    public TResult Match<TResult>(Func<TResult> onManagement, Func<TResult> onData, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Management => onManagement(),
            _ when this == Data => onData(),
            _ => otherwise(Value)
        };

    public void Match(Action onManagement, Action onData, Action<string> otherwise)
    {
        if (this == Management) onManagement();
        else if (this == Data) onData();
        else otherwise(Value);
    }
}
