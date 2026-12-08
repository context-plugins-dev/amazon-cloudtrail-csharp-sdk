using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

/// <summary>
/// The status of the query. This can be QUEUED, RUNNING, FINISHED, FAILED, TIMED_OUT, or CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryStatusQuery>))]
public sealed class QueryStatusQuery : OpenStringEnum<QueryStatusQuery>
{
    private QueryStatusQuery(string value) : base(value)
    {
    }

    public static readonly QueryStatusQuery Queued = new("QUEUED");

    public static readonly QueryStatusQuery Running = new("RUNNING");

    public static readonly QueryStatusQuery Finished = new("FINISHED");

    public static readonly QueryStatusQuery Failed = new("FAILED");

    public static readonly QueryStatusQuery Cancelled = new("CANCELLED");

    public static readonly QueryStatusQuery TimedOut = new("TIMED_OUT");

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
