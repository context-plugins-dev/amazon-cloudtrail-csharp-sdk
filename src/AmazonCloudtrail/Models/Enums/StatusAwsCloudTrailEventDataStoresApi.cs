using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of event data store creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudTrailEventDataStoresApi>))]
public sealed class StatusAwsCloudTrailEventDataStoresApi : OpenStringEnum<StatusAwsCloudTrailEventDataStoresApi>
{
    private StatusAwsCloudTrailEventDataStoresApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudTrailEventDataStoresApi Created = new("CREATED");

    public static readonly StatusAwsCloudTrailEventDataStoresApi Enabled = new("ENABLED");

    public static readonly StatusAwsCloudTrailEventDataStoresApi PendingDeletion = new("PENDING_DELETION");

    public static readonly StatusAwsCloudTrailEventDataStoresApi StartingIngestion = new("STARTING_INGESTION");

    public static readonly StatusAwsCloudTrailEventDataStoresApi StoppingIngestion = new("STOPPING_INGESTION");

    public static readonly StatusAwsCloudTrailEventDataStoresApi StoppedIngestion = new("STOPPED_INGESTION");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onEnabled,
        Func<TResult> onPendingDeletion,
        Func<TResult> onStartingIngestion,
        Func<TResult> onStoppingIngestion,
        Func<TResult> onStoppedIngestion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Enabled => onEnabled(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == StartingIngestion => onStartingIngestion(),
            _ when this == StoppingIngestion => onStoppingIngestion(),
            _ when this == StoppedIngestion => onStoppedIngestion(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onEnabled,
        Action onPendingDeletion,
        Action onStartingIngestion,
        Action onStoppingIngestion,
        Action onStoppedIngestion,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Enabled) onEnabled();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == StartingIngestion) onStartingIngestion();
        else if (this == StoppingIngestion) onStoppingIngestion();
        else if (this == StoppedIngestion) onStoppedIngestion();
        else otherwise(Value);
    }
}
