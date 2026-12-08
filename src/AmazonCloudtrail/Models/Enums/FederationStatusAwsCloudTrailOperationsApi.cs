using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The federation status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FederationStatusAwsCloudTrailOperationsApi>))]
public sealed class FederationStatusAwsCloudTrailOperationsApi : OpenStringEnum<FederationStatusAwsCloudTrailOperationsApi>
{
    private FederationStatusAwsCloudTrailOperationsApi(string value) : base(value)
    {
    }

    public static readonly FederationStatusAwsCloudTrailOperationsApi Enabling = new("ENABLING");

    public static readonly FederationStatusAwsCloudTrailOperationsApi Enabled = new("ENABLED");

    public static readonly FederationStatusAwsCloudTrailOperationsApi Disabling = new("DISABLING");

    public static readonly FederationStatusAwsCloudTrailOperationsApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
