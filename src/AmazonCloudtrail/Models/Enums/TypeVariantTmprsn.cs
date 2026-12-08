using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The type of dashboard.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantTmprsn>))]
public sealed class TypeVariantTmprsn : OpenStringEnum<TypeVariantTmprsn>
{
    private TypeVariantTmprsn(string value) : base(value)
    {
    }

    public static readonly TypeVariantTmprsn Managed = new("MANAGED");

    public static readonly TypeVariantTmprsn Custom = new("CUSTOM");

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
