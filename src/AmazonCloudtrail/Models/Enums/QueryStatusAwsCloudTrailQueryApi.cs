using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// Shows the status of a query after a CancelQuery request. Typically, the values shown are either RUNNING or CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryStatusAwsCloudTrailQueryApi>))]
public sealed class QueryStatusAwsCloudTrailQueryApi : OpenStringEnum<QueryStatusAwsCloudTrailQueryApi>
{
    private QueryStatusAwsCloudTrailQueryApi(string value) : base(value)
    {
    }

    public static readonly QueryStatusAwsCloudTrailQueryApi Queued = new("QUEUED");

    public static readonly QueryStatusAwsCloudTrailQueryApi Running = new("RUNNING");

    public static readonly QueryStatusAwsCloudTrailQueryApi Finished = new("FINISHED");

    public static readonly QueryStatusAwsCloudTrailQueryApi Failed = new("FAILED");

    public static readonly QueryStatusAwsCloudTrailQueryApi Cancelled = new("CANCELLED");

    public static readonly QueryStatusAwsCloudTrailQueryApi TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onFinished,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Finished => onFinished(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onFinished,
        Action onFailed,
        Action onCancelled,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Finished) onFinished();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
