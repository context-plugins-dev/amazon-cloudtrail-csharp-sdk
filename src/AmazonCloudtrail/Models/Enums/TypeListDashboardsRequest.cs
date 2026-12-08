using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Specify a dashboard type to filter on: CUSTOM or MANAGED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeListDashboardsRequest>))]
public sealed class TypeListDashboardsRequest : OpenStringEnum<TypeListDashboardsRequest>
{
    private TypeListDashboardsRequest(string value) : base(value)
    {
    }

    public static readonly TypeListDashboardsRequest Managed = new("MANAGED");

    public static readonly TypeListDashboardsRequest Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onManaged, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onCustom, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
