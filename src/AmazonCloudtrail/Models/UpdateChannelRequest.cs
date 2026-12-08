using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record UpdateChannelRequest
{
    /// <summary>
    /// The ARN or ID (the ARN suffix) of the channel that you want to update.
    /// </summary>
    [JsonPropertyName("Channel")]
    public required string Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARNs of event data stores that you want to log events arriving through the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<Destination>? Destinations { get; init; }

    /// <summary>
    /// Changes the name of the channel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateChannelRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Channel.ValueEquals(other.Channel)
            && Destinations.ValueEquals(other.Destinations)
            && Name.ValueEquals(other.Name)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Channel);
        hash.AddValue(Destinations);
        hash.AddValue(Name);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
