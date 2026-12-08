using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record ContextKeySelector
{
    /// <summary>
    /// Specifies the type of the event record field in ContextKeySelector. Valid values include RequestContext, TagContext.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAwsCloudTrailOperationsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of keys defined by Type to be included in CloudTrail enriched events.
    /// </summary>
    [JsonPropertyName("Equals")]
    public required IReadOnlyList<string> EqualsValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContextKeySelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && EqualsValue.ValueEquals(other.EqualsValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(EqualsValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
