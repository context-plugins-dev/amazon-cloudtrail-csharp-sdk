using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Specifies the event category. If you do not specify an event category, events of the category are not returned in the response. For example, if you do not specify insight as the value of EventCategory, no Insights events are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventCategory>))]
public sealed class EventCategory : OpenStringEnum<EventCategory>
{
    private EventCategory(string value) : base(value)
    {
    }

    public static readonly EventCategory Insight = new("insight");

    public TResult Match<TResult>(Func<TResult> onInsight, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insight => onInsight(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsight, Action<string> otherwise)
    {
        if (this == Insight) onInsight();
        else otherwise(Value);
    }
}
