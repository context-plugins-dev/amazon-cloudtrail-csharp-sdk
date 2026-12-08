using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record GetEventDataStoreResponse
{
    /// <summary>
    /// The event data store Amazon Resource Number (ARN).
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
    /// The status of an event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusVariantRnmrbt? Status { get; init; }

    /// <summary>
    /// The advanced event selectors used to select events for the data store.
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
    /// Indicates whether an event data store is collecting logged events for an organization in Organizations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationEnabled")]
    public bool? OrganizationEnabled { get; init; }

    /// <summary>
    /// The retention period of the event data store, in days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetentionPeriod")]
    public int? RetentionPeriod { get; init; }

    /// <summary>
    /// Indicates that termination protection is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminationProtectionEnabled")]
    public bool? TerminationProtectionEnabled { get; init; }

    /// <summary>
    /// The timestamp of the event data store's creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// Shows the time that an event data store was updated, if applicable. UpdatedTimestamp is always either the same or newer than the time shown in CreatedTimestamp.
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

    /// <summary>
    /// Indicates the Lake query federation status. The status is ENABLED if Lake query federation is enabled, or DISABLED if Lake query federation is disabled. You cannot delete an event data store if the FederationStatus is ENABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederationStatus")]
    public FederationStatus? FederationStatus { get; init; }

    /// <summary>
    /// If Lake query federation is enabled, provides the ARN of the federation role used to access the resources for the federated event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederationRoleArn")]
    public string? FederationRoleArn { get; init; }

    /// <summary>
    /// The partition keys for the event data store. To improve query performance and efficiency, CloudTrail Lake organizes event data into partitions based on values derived from partition keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionKeys")]
    public IReadOnlyList<PartitionKey>? PartitionKeys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEventDataStoreResponse? other)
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
            && FederationStatus.ValueEquals(other.FederationStatus)
            && FederationRoleArn.ValueEquals(other.FederationRoleArn)
            && PartitionKeys.ValueEquals(other.PartitionKeys)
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
        hash.AddValue(FederationStatus);
        hash.AddValue(FederationRoleArn);
        hash.AddValue(PartitionKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
