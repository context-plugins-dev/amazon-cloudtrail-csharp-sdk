using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record PutAuditEventsResponse
{
    /// <summary>
    /// Lists events in the provided event payload that were successfully ingested into CloudTrail.
    /// </summary>
    [JsonPropertyName("successful")]
    public required IReadOnlyList<AuditEventResultEntry> Successful
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lists events in the provided event payload that could not be ingested into CloudTrail, and includes the error code and error message returned for events that could not be ingested.
    /// </summary>
    [JsonPropertyName("failed")]
    public required IReadOnlyList<ResultErrorEntry> Failed
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutAuditEventsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Successful.ValueEquals(other.Successful)
            && Failed.ValueEquals(other.Failed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Successful);
        hash.AddValue(Failed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
