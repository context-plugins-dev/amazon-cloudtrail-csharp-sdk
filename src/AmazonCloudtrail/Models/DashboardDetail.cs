using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record DashboardDetail
{
    /// <summary>
    /// The ARN for the dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashboardArn")]
    public string? DashboardArn { get; init; }

    /// <summary>
    /// The type of dashboard.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantTmprsn? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
