using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Shows the status of the import after a StartImport request. An import finishes with a status of COMPLETED if there were no failures, or FAILED if there were failures.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatusStartImportResponse>))]
public sealed class ImportStatusStartImportResponse : OpenStringEnum<ImportStatusStartImportResponse>
{
    private ImportStatusStartImportResponse(string value) : base(value)
    {
    }

    public static readonly ImportStatusStartImportResponse Initializing = new("INITIALIZING");

    public static readonly ImportStatusStartImportResponse InProgress = new("IN_PROGRESS");

    public static readonly ImportStatusStartImportResponse Failed = new("FAILED");

    public static readonly ImportStatusStartImportResponse Stopped = new("STOPPED");

    public static readonly ImportStatusStartImportResponse Completed = new("COMPLETED");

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
