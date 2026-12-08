using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The type of destination for events arriving from a channel. For channels used for a CloudTrail Lake integration, the value is EVENT_DATA_STORE. For service-linked channels, the value is AWS_SERVICE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum EventDataStore = new("EVENT_DATA_STORE");

    public static readonly TypeEnum AwsService = new("AWS_SERVICE");

    public TResult Match<TResult>(Func<TResult> onEventDataStore,
        Func<TResult> onAwsService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EventDataStore => onEventDataStore(),
            _ when this == AwsService => onAwsService(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventDataStore, Action onAwsService, Action<string> otherwise)
    {
        if (this == EventDataStore) onEventDataStore();
        else if (this == AwsService) onAwsService();
        else otherwise(Value);
    }
}
