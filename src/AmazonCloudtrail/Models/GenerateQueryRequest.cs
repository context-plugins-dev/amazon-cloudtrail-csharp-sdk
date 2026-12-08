using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record GenerateQueryRequest
{
    /// <summary>
    /// The ARN (or ID suffix of the ARN) of the event data store that you want to query. You can only specify one event data store.
    /// </summary>
    [JsonPropertyName("EventDataStores")]
    public required IReadOnlyList<string> EventDataStores
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The prompt that you want to use to generate the query. The prompt must be in English. For example prompts, see Example prompts in the CloudTrail user guide.
    /// </summary>
    [JsonPropertyName("Prompt")]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GenerateQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventDataStores.ValueEquals(other.EventDataStores)
            && Prompt.ValueEquals(other.Prompt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventDataStores);
        hash.AddValue(Prompt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
