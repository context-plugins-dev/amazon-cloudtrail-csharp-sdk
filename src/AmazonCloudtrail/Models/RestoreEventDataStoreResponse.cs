using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record RestoreEventDataStoreResponse
{
    /// <summary>
    /// The event data store ARN.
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
    /// The status of the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRestoreEventDataStoreResponse? Status { get; init; }

    /// <summary>
    /// The advanced event selectors that were used to select events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    /// <summary>
    /// Indicates whether the event data store is collecting events from all Regions, or only from the Region in which the event data store was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiRegionEnabled")]
    public bool? MultiRegionEnabled { get; init; }

    /// <summary>
    /// Indicates whether an event data store is collecting logged events for an organization in Organizations.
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
    /// Indicates that termination protection is enabled and the event data store cannot be automatically deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    /// <summary>
    /// The timestamp of an event data store's creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp that shows when an event data store was updated, if applicable. UpdatedTimestamp is always either the same or newer than the time shown in CreatedTimestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTimestamp")]
    public DateTimeOffset? UpdatedTimestamp { get; init; }

    /// <summary>
    /// Specifies the KMS key ID that encrypts the events delivered by CloudTrail. The value is a fully specified ARN to a KMS key in the following format. arn:aws:kms:us-east-2:123456789012:key/12345678-1234-1234-1234-123456789012
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The billing mode for the event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingModeVariantFrcsmb? BillingMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RestoreEventDataStoreResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventDataStoreArn.ValueEquals(other.EventDataStoreArn)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && AdvancedEventSelectors.ValueEquals(other.AdvancedEventSelectors)
            && MultiRegionEnabled.ValueEquals(other.MultiRegionEnabled)
            && OrganizationEnabled.ValueEquals(other.OrganizationEnabled)
            && RetentionPeriod.ValueEquals(other.RetentionPeriod)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && BillingMode.ValueEquals(other.BillingMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventDataStoreArn);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(AdvancedEventSelectors);
        hash.AddValue(MultiRegionEnabled);
        hash.AddValue(OrganizationEnabled);
        hash.AddValue(RetentionPeriod);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(KmsKeyId);
        hash.AddValue(BillingMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
