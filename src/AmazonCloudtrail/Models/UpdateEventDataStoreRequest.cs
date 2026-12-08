using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record UpdateEventDataStoreRequest
{
    /// <summary>
    /// The ARN (or the ID suffix of the ARN) of the event data store that you want to update.
    /// </summary>
    [JsonPropertyName("EventDataStore")]
    public required string EventDataStore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event data store name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The advanced event selectors used to select events for the event data store. You can configure up to five advanced event selectors for each event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedEventSelectors")]
    public IReadOnlyList<AdvancedEventSelector>? AdvancedEventSelectors { get; init; }

    /// <summary>
    /// Specifies whether an event data store collects events from all Regions, or only from the Region in which it was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiRegionEnabled")]
    public bool? MultiRegionEnabled { get; init; }

    /// <summary>
    /// Specifies whether an event data store collects events logged for an organization in Organizations. Only the management account for the organization can convert an organization event data store to a non-organization event data store, or convert a non-organization event data store to an organization event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationEnabled")]
    public bool? OrganizationEnabled { get; init; }

    /// <summary>
    /// The retention period of the event data store, in days. If BillingMode is set to EXTENDABLE_RETENTION_PRICING, you can set a retention period of up to 3653 days, the equivalent of 10 years. If BillingMode is set to FIXED_RETENTION_PRICING, you can set a retention period of up to 2557 days, the equivalent of seven years. CloudTrail Lake determines whether to retain an event by checking if the eventTime of the event is within the specified retention period. For example, if you set a retention period of 90 days, CloudTrail will remove events when the eventTime is older than 90 days. If you decreas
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
    /// Specifies the KMS key ID to use to encrypt the events delivered by CloudTrail. The value can be an alias name prefixed by alias/, a fully specified ARN to an alias, a fully specified ARN to a key, or a globally unique identifier. Disabling or deleting the KMS key, or removing CloudTrail permissions on the key, prevents CloudTrail from logging events to the event data store, and prevents users from querying the data in the event data store that was encrypted with the key. After you associate an event data store with a KMS key, the KMS key cannot be removed or changed. Before you disable or dele
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// You can't change the billing mode from EXTENDABLE_RETENTION_PRICING to FIXED_RETENTION_PRICING. If BillingMode is set to EXTENDABLE_RETENTION_PRICING and you want to use FIXED_RETENTION_PRICING instead, you'll need to stop ingestion on the event data store and create a new event data store that uses FIXED_RETENTION_PRICING. The billing mode for the event data store determines the cost for ingesting events and the default and maximum retention period for the event data store. The following are the possible values: EXTENDABLE_RETENTION_PRICING - This billing mode is generally recommended if you
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingModeUpdateEventDataStoreRequest? BillingMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEventDataStoreRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventDataStore.ValueEquals(other.EventDataStore)
            && Name.ValueEquals(other.Name)
            && AdvancedEventSelectors.ValueEquals(other.AdvancedEventSelectors)
            && MultiRegionEnabled.ValueEquals(other.MultiRegionEnabled)
            && OrganizationEnabled.ValueEquals(other.OrganizationEnabled)
            && RetentionPeriod.ValueEquals(other.RetentionPeriod)
            && TerminationProtectionEnabled.ValueEquals(other.TerminationProtectionEnabled)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && BillingMode.ValueEquals(other.BillingMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventDataStore);
        hash.AddValue(Name);
        hash.AddValue(AdvancedEventSelectors);
        hash.AddValue(MultiRegionEnabled);
        hash.AddValue(OrganizationEnabled);
        hash.AddValue(RetentionPeriod);
        hash.AddValue(TerminationProtectionEnabled);
        hash.AddValue(KmsKeyId);
        hash.AddValue(BillingMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
