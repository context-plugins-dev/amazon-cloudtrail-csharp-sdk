using System.Net.Http;

namespace AmazonCloudtrail.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
