using AmazonCloudtrail.Models;

namespace AmazonCloudtrail.Requests.Operations;

/// <summary>
/// The inputs of the PutAuditEvents operation.
/// </summary>
public sealed record PutAuditEventsOperationRequest
{
    /// <summary>
    /// The ARN or ID (the ARN suffix) of a channel.
    /// </summary>
    public required string ChannelArn { get; init; }

    /// <summary>
    /// A unique identifier that is conditionally required when the channel's resource policy includes an external ID. This value can be any string, such as a passphrase or account number.
    /// </summary>
    public string? ExternalId { get; init; }

    public PutAuditEventsRequest? Body { get; init; }
}
