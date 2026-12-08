using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Template>))]
public sealed class Template : OpenStringEnum<Template>
{
    private Template(string value) : base(value)
    {
    }

    public static readonly Template ApiActivity = new("API_ACTIVITY");

    public static readonly Template ResourceAccess = new("RESOURCE_ACCESS");

    public static readonly Template UserActions = new("USER_ACTIONS");

    public TResult Match<TResult>(Func<TResult> onApiActivity,
        Func<TResult> onResourceAccess,
        Func<TResult> onUserActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApiActivity => onApiActivity(),
            _ when this == ResourceAccess => onResourceAccess(),
            _ when this == UserActions => onUserActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onApiActivity, Action onResourceAccess, Action onUserActions, Action<string> otherwise)
    {
        if (this == ApiActivity) onApiActivity();
        else if (this == ResourceAccess) onResourceAccess();
        else if (this == UserActions) onUserActions();
        else otherwise(Value);
    }
}
