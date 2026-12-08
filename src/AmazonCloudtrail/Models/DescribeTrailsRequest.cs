using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Models;

public record DescribeTrailsRequest
{
    /// <summary>
    /// Specifies a list of trail names, trail ARNs, or both, of the trails to describe. The format of a trail ARN is: arn:aws:cloudtrail:us-east-2:123456789012:trail/MyTrail If an empty list is specified, information for the trail in the current Region is returned. If an empty list is specified and IncludeShadowTrails is false, then information for all trails in the current Region is returned. If an empty list is specified and IncludeShadowTrails is null or true, then information for all trails in the current Region and any associated shadow trails in other Regions is returned. If one or more trail n
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trailNameList")]
    public IReadOnlyList<string>? TrailNameList { get; init; }

    /// <summary>
    /// Specifies whether to include shadow trails in the response. A shadow trail is the replication in a Region of a trail that was created in a different Region, or in the case of an organization trail, the replication of an organization trail in member accounts. If you do not include shadow trails, organization trails in a member account and Region replication trails will not be returned. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeShadowTrails")]
    public bool? IncludeShadowTrails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTrailsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrailNameList.ValueEquals(other.TrailNameList)
            && IncludeShadowTrails.ValueEquals(other.IncludeShadowTrails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrailNameList);
        hash.AddValue(IncludeShadowTrails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
