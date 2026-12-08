using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record PutAuditEventsRequest
{
    /// <summary>
    /// The JSON payload of events that you want to ingest. You can also point to the JSON event payload in a file.
    /// </summary>
    [JsonPropertyName("auditEvents")]
    public required IReadOnlyList<AuditEvent> AuditEvents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutAuditEventsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuditEvents.ValueEquals(other.AuditEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuditEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
