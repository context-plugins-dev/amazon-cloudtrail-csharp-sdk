using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The dashboard type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudTrailDashboardApi>))]
public sealed class TypeAwsCloudTrailDashboardApi : OpenStringEnum<TypeAwsCloudTrailDashboardApi>
{
    private TypeAwsCloudTrailDashboardApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudTrailDashboardApi Managed = new("MANAGED");

    public static readonly TypeAwsCloudTrailDashboardApi Custom = new("CUSTOM");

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
