using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record Event
{
    /// <summary>
    /// The CloudTrail ID of the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventId")]
    public string? EventId { get; init; }

    /// <summary>
    /// The name of the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventName")]
    public string? EventName { get; init; }

    /// <summary>
    /// Information about whether the event is a write event or a read event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadOnly")]
    public string? ReadOnly { get; init; }

    /// <summary>
    /// The Amazon Web Services access key ID that was used to sign the request. If the request was made with temporary security credentials, this is the access key ID of the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// The date and time of the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTime")]
    public DateTimeOffset? EventTime { get; init; }

    /// <summary>
    /// The Amazon Web Services service to which the request was made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSource")]
    public string? EventSource { get; init; }

    /// <summary>
    /// A user name or role name of the requester that called the API in the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// A list of resources referenced by the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<Resource>? Resources { get; init; }

    /// <summary>
    /// A JSON string that contains a representation of the event returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudTrailEvent")]
    public string? CloudTrailEvent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && EventName.ValueEquals(other.EventName)
            && ReadOnly.ValueEquals(other.ReadOnly)
            && AccessKeyId.ValueEquals(other.AccessKeyId)
            && EventTime.ValueEquals(other.EventTime)
            && EventSource.ValueEquals(other.EventSource)
            && Username.ValueEquals(other.Username)
            && Resources.ValueEquals(other.Resources)
            && CloudTrailEvent.ValueEquals(other.CloudTrailEvent)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(EventName);
        hash.AddValue(ReadOnly);
        hash.AddValue(AccessKeyId);
        hash.AddValue(EventTime);
        hash.AddValue(EventSource);
        hash.AddValue(Username);
        hash.AddValue(Resources);
        hash.AddValue(CloudTrailEvent);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
