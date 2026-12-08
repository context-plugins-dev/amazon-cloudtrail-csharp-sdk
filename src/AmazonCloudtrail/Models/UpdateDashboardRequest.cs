using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record UpdateDashboardRequest
{
    /// <summary>
    /// The name or ARN of the dashboard.
    /// </summary>
    [JsonPropertyName("DashboardId")]
    public required string DashboardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of widgets for the dashboard. A custom dashboard can have a maximum of 10 widgets. To add new widgets, pass in an array that includes the existing widgets along with any new widgets. Run the GetDashboard operation to get the list of widgets for the dashboard. To remove widgets, pass in an array that includes the existing widgets minus the widgets you want removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Widgets")]
    public IReadOnlyList<RequestWidget>? Widgets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshSchedule")]
    public RefreshSchedule? RefreshSchedule { get; init; }

    /// <summary>
    /// Specifies whether termination protection is enabled for the dashboard. If termination protection is enabled, you cannot delete the dashboard until termination protection is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDashboardRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DashboardId.ValueEquals(other.DashboardId)
            && Widgets.ValueEquals(other.Widgets)
            && RefreshSchedule.ValueEquals(other.RefreshSchedule)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DashboardId);
        hash.AddValue(Widgets);
        hash.AddValue(RefreshSchedule);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
