using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of the dashboard.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetDashboardResponse>))]
public sealed class StatusGetDashboardResponse : OpenStringEnum<StatusGetDashboardResponse>
{
    private StatusGetDashboardResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetDashboardResponse Creating = new("CREATING");

    public static readonly StatusGetDashboardResponse Created = new("CREATED");

    public static readonly StatusGetDashboardResponse Updating = new("UPDATING");

    public static readonly StatusGetDashboardResponse Updated = new("UPDATED");

    public static readonly StatusGetDashboardResponse Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onUpdating,
        Func<TResult> onUpdated,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Updating => onUpdating(),
            _ when this == Updated => onUpdated(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onUpdating,
        Action onUpdated,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Updating) onUpdating();
        else if (this == Updated) onUpdated();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
