using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of the import.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatus>))]
public sealed class ImportStatus : OpenStringEnum<ImportStatus>
{
    private ImportStatus(string value) : base(value)
    {
    }

    public static readonly ImportStatus Initializing = new("INITIALIZING");

    public static readonly ImportStatus InProgress = new("IN_PROGRESS");

    public static readonly ImportStatus Failed = new("FAILED");

    public static readonly ImportStatus Stopped = new("STOPPED");

    public static readonly ImportStatus Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onInProgress,
        Action onFailed,
        Action onStopped,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
