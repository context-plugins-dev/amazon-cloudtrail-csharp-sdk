using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record AdvancedEventSelector
{
    /// <summary>
    /// An optional, descriptive name for an advanced event selector, such as "Log data events for only two S3 buckets".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Contains all selector statements in an advanced event selector.
    /// </summary>
    [JsonPropertyName("FieldSelectors")]
    public required IReadOnlyList<AdvancedFieldSelector> FieldSelectors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdvancedEventSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && FieldSelectors.ValueEquals(other.FieldSelectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(FieldSelectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
