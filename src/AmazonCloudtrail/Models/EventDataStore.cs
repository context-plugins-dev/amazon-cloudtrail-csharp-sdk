using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record EventDataStore
{
    /// <summary>
    /// The ARN of the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDataStoreArn")]
    public string? EventDataStoreArn { get; init; }

    /// <summary>
    /// The name of the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Indicates whether the event data store is protected from termination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    /// <summary>
    /// The status of an event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusVariantRnmrbt? Status { get; init; }

    /// <summary>
    /// The advanced event selectors that were used to select events for the data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    /// <summary>
    /// Indicates whether the event data store includes events from all Regions, or only from the Region in which it was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiRegionEnabled")]
    public bool? MultiRegionEnabled { get; init; }

    /// <summary>
    /// Indicates that an event data store is collecting logged events for an organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationEnabled")]
    public bool? OrganizationEnabled { get; init; }

    /// <summary>
    /// The retention period, in days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetentionPeriod")]
    public int? RetentionPeriod { get; init; }

    /// <summary>
    /// The timestamp of the event data store's creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp showing when an event data store was updated, if applicable. UpdatedTimestamp is always either the same or newer than the time shown in CreatedTimestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTimestamp")]
    public DateTimeOffset? UpdatedTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventDataStore? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventDataStoreArn.ValueEquals(other.EventDataStoreArn)
            && Name.ValueEquals(other.Name)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && Status.ValueEquals(other.Status)
            && AdvancedEventSelectors.ValueEquals(other.AdvancedEventSelectors)
            && MultiRegionEnabled.ValueEquals(other.MultiRegionEnabled)
            && OrganizationEnabled.ValueEquals(other.OrganizationEnabled)
            && RetentionPeriod.ValueEquals(other.RetentionPeriod)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventDataStoreArn);
        hash.AddValue(Name);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(Status);
        hash.AddValue(AdvancedEventSelectors);
        hash.AddValue(MultiRegionEnabled);
        hash.AddValue(OrganizationEnabled);
        hash.AddValue(RetentionPeriod);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
