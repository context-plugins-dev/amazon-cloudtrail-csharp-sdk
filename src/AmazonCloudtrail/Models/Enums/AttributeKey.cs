using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Specifies an attribute on which to filter the events returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeKey>))]
public sealed class AttributeKey : OpenStringEnum<AttributeKey>
{
    private AttributeKey(string value) : base(value)
    {
    }

    public static readonly AttributeKey EventId = new("EventId");

    public static readonly AttributeKey EventName = new("EventName");

    public static readonly AttributeKey ReadOnly = new("ReadOnly");

    public static readonly AttributeKey Username = new("Username");

    public static readonly AttributeKey ResourceType = new("ResourceType");

    public static readonly AttributeKey ResourceName = new("ResourceName");

    public static readonly AttributeKey EventSource = new("EventSource");

    public static readonly AttributeKey AccessKeyId = new("AccessKeyId");

    public TResult Match<TResult>(Func<TResult> onEventId,
        Func<TResult> onEventName,
        Func<TResult> onReadOnly,
        Func<TResult> onUsername,
        Func<TResult> onResourceType,
        Func<TResult> onResourceName,
        Func<TResult> onEventSource,
        Func<TResult> onAccessKeyId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EventId => onEventId(),
            _ when this == EventName => onEventName(),
            _ when this == ReadOnly => onReadOnly(),
            _ when this == Username => onUsername(),
            _ when this == ResourceType => onResourceType(),
            _ when this == ResourceName => onResourceName(),
            _ when this == EventSource => onEventSource(),
            _ when this == AccessKeyId => onAccessKeyId(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventId,
        Action onEventName,
        Action onReadOnly,
        Action onUsername,
        Action onResourceType,
        Action onResourceName,
        Action onEventSource,
        Action onAccessKeyId,
        Action<string> otherwise)
    {
        if (this == EventId) onEventId();
        else if (this == EventName) onEventName();
        else if (this == ReadOnly) onReadOnly();
        else if (this == Username) onUsername();
        else if (this == ResourceType) onResourceType();
        else if (this == ResourceName) onResourceName();
        else if (this == EventSource) onEventSource();
        else if (this == AccessKeyId) onAccessKeyId();
        else otherwise(Value);
    }
}
