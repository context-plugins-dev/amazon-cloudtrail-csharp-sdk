using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of the event data store.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRestoreEventDataStoreResponse>))]
public sealed class StatusRestoreEventDataStoreResponse : OpenStringEnum<StatusRestoreEventDataStoreResponse>
{
    private StatusRestoreEventDataStoreResponse(string value) : base(value)
    {
    }

    public static readonly StatusRestoreEventDataStoreResponse Created = new("CREATED");

    public static readonly StatusRestoreEventDataStoreResponse Enabled = new("ENABLED");

    public static readonly StatusRestoreEventDataStoreResponse PendingDeletion = new("PENDING_DELETION");

    public static readonly StatusRestoreEventDataStoreResponse StartingIngestion = new("STARTING_INGESTION");

    public static readonly StatusRestoreEventDataStoreResponse StoppingIngestion = new("STOPPING_INGESTION");

    public static readonly StatusRestoreEventDataStoreResponse StoppedIngestion = new("STOPPED_INGESTION");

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
