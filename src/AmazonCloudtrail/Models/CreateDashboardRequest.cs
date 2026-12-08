using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record CreateDashboardRequest
{
    /// <summary>
    /// The name of the dashboard. The name must be unique to your account. To create the Highlights dashboard, the name must be AWSCloudTrail-Highlights.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshSchedule")]
    public RefreshSchedule? RefreshSchedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagsList")]
    public IReadOnlyList<Tag>? TagsList { get; init; }

    /// <summary>
    /// Specifies whether termination protection is enabled for the dashboard. If termination protection is enabled, you cannot delete the dashboard until termination protection is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    /// <summary>
    /// An array of widgets for a custom dashboard. A custom dashboard can have a maximum of ten widgets. You do not need to specify widgets for the Highlights dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Widgets")]
    public IReadOnlyList<RequestWidget>? Widgets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDashboardRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RefreshSchedule.ValueEquals(other.RefreshSchedule)
            && TagsList.ValueEquals(other.TagsList)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && Widgets.ValueEquals(other.Widgets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RefreshSchedule);
        hash.AddValue(TagsList);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(Widgets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
