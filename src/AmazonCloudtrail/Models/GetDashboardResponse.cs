using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record GetDashboardResponse
{
    /// <summary>
    /// The ARN for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashboardArn")]
    public string? DashboardArn { get; init; }

    /// <summary>
    /// The type of dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantTmprsn? Type { get; init; }

    /// <summary>
    /// The status of the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusGetDashboardResponse? Status { get; init; }

    /// <summary>
    /// An array of widgets for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Widgets")]
    public IReadOnlyList<Widget>? Widgets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshSchedule")]
    public RefreshSchedule? RefreshSchedule { get; init; }

    /// <summary>
    /// The timestamp that shows when the dashboard was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp that shows when the dashboard was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTimestamp")]
    public DateTimeOffset? UpdatedTimestamp { get; init; }

    /// <summary>
    /// The ID of the last dashboard refresh.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRefreshId")]
    public string? LastRefreshId { get; init; }

    /// <summary>
    /// Provides information about failures for the last scheduled refresh.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRefreshFailureReason")]
    public string? LastRefreshFailureReason { get; init; }

    /// <summary>
    /// Indicates whether termination protection is enabled for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDashboardResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DashboardArn.ValueEquals(other.DashboardArn)
            && Type.ValueEquals(other.Type)
            && Status.ValueEquals(other.Status)
            && Widgets.ValueEquals(other.Widgets)
            && RefreshSchedule.ValueEquals(other.RefreshSchedule)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && LastRefreshId.ValueEquals(other.LastRefreshId)
            && LastRefreshFailureReason.ValueEquals(other.LastRefreshFailureReason)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DashboardArn);
        hash.AddValue(Type);
        hash.AddValue(Status);
        hash.AddValue(Widgets);
        hash.AddValue(RefreshSchedule);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(LastRefreshId);
        hash.AddValue(LastRefreshFailureReason);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
