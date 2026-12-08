using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Extensions;
using AmazonCloudtrail.Core.Models;
using AmazonCloudtrail.Models.Enums;

namespace AmazonCloudtrail.Models;

public record GetImportResponse
{
    /// <summary>
    /// The ID of the import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportId")]
    public string? ImportId { get; init; }

    /// <summary>
    /// The ARN of the destination event data store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<string>? Destinations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportSource")]
    public ImportSource? ImportSource { get; init; }

    /// <summary>
    /// Used with EndEventTime to bound a StartImport request, and limit imported trail events to only those events logged within a specified time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartEventTime")]
    public DateTimeOffset? StartEventTime { get; init; }

    /// <summary>
    /// Used with StartEventTime to bound a StartImport request, and limit imported trail events to only those events logged within a specified time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndEventTime")]
    public DateTimeOffset? EndEventTime { get; init; }

    /// <summary>
    /// The status of the import.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportStatus")]
    public ImportStatus? ImportStatus { get; init; }

    /// <summary>
    /// The timestamp of the import's creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTimestamp")]
    public DateTimeOffset? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp of when the import was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTimestamp")]
    public DateTimeOffset? UpdatedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportStatistics")]
    public ImportStatistics? ImportStatistics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetImportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImportId.ValueEquals(other.ImportId)
            && Destinations.ValueEquals(other.Destinations)
            && ImportSource.ValueEquals(other.ImportSource)
            && StartEventTime.ValueEquals(other.StartEventTime)
            && EndEventTime.ValueEquals(other.EndEventTime)
            && ImportStatus.ValueEquals(other.ImportStatus)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && UpdatedTimestamp.ValueEquals(other.UpdatedTimestamp)
            && ImportStatistics.ValueEquals(other.ImportStatistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImportId);
        hash.AddValue(Destinations);
        hash.AddValue(ImportSource);
        hash.AddValue(StartEventTime);
        hash.AddValue(EndEventTime);
        hash.AddValue(ImportStatus);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(UpdatedTimestamp);
        hash.AddValue(ImportStatistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
