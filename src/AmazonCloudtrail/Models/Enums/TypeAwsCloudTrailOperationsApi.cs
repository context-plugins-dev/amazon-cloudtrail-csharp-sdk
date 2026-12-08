using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Specifies the type of the event record field in ContextKeySelector. Valid values include RequestContext, TagContext.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudTrailOperationsApi>))]
public sealed class TypeAwsCloudTrailOperationsApi : OpenStringEnum<TypeAwsCloudTrailOperationsApi>
{
    private TypeAwsCloudTrailOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudTrailOperationsApi TagContext = new("TagContext");

    public static readonly TypeAwsCloudTrailOperationsApi RequestContext = new("RequestContext");

    public TResult Match<TResult>(Func<TResult> onTagContext,
        Func<TResult> onRequestContext,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TagContext => onTagContext(),
            _ when this == RequestContext => onRequestContext(),
            _ => otherwise(Value)
        };

    public void Match(Action onTagContext, Action onRequestContext, Action<string> otherwise)
    {
        if (this == TagContext) onTagContext();
        else if (this == RequestContext) onRequestContext();
        else otherwise(Value);
    }
}
