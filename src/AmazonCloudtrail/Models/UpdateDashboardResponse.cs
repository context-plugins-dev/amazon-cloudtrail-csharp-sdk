using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record UpdateDashboardResponse
{
    /// <summary>
    /// The ARN for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashboardArn")]
    public string? DashboardArn { get; init; }

    /// <summary>
    /// The name for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantTmprsn? Type { get; init; }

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
    /// Indicates whether termination protection is enabled for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    /// <summary>
    /// The timestamp that shows when the dashboard was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp that shows when the dashboard was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTimestamp")]
    public DateTimeOffset? UpdatedTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDashboardResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DashboardArn.ValueEquals(other.DashboardArn)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Widgets.ValueEquals(other.Widgets)
            && RefreshSchedule.ValueEquals(other.RefreshSchedule)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DashboardArn);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Widgets);
        hash.AddValue(RefreshSchedule);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
