using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The unit to use for the refresh. For custom dashboards, the unit can be HOURS or DAYS. For the Highlights dashboard, the Unit must be HOURS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Hours = new("HOURS");

    public static readonly Unit Days = new("DAYS");

    public TResult Match<TResult>(Func<TResult> onHours, Func<TResult> onDays, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hours => onHours(),
            _ when this == Days => onDays(),
            _ => otherwise(Value)
        };

    public void Match(Action onHours, Action onDays, Action<string> otherwise)
    {
        if (this == Hours) onHours();
        else if (this == Days) onDays();
        else otherwise(Value);
    }
}
