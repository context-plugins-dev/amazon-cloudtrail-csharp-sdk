using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record CreateDashboardResponse
{
    /// <summary>
    /// The ARN for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashboardArn")]
    public string? DashboardArn { get; init; }

    /// <summary>
    /// The name of the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The dashboard type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsCloudTrailDashboardApi? Type { get; init; }

    /// <summary>
    /// An array of widgets for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Widgets")]
    public IReadOnlyList<Widget>? Widgets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagsList")]
    public IReadOnlyList<Tag>? TagsList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshSchedule")]
    public RefreshSchedule? RefreshSchedule { get; init; }

    /// <summary>
    /// Indicates whether termination protection is enabled for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDashboardResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DashboardArn.ValueEquals(other.DashboardArn)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Widgets.ValueEquals(other.Widgets)
            && TagsList.ValueEquals(other.TagsList)
            && RefreshSchedule.ValueEquals(other.RefreshSchedule)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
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
        hash.AddValue(TagsList);
        hash.AddValue(RefreshSchedule);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
